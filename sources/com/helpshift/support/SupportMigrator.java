package com.helpshift.support;

import android.content.Context;
import android.os.Environment;
import com.facebook.appevents.AppEventsConstants;
import com.helpshift.account.dao.legacy.AndroidLegacyProfileDAO;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.common.ListUtils;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.common.platform.Platform;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dao.ConversationDAO;
import com.helpshift.conversation.dto.IssueState;
import com.helpshift.support.storage.LegacyUserDataMigrator;
import com.helpshift.support.storage.SupportKVStoreMigrator;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.VersionName;
import java.io.File;
import java.util.HashSet;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class SupportMigrator {
    public static final String TAG = "Helpshift_SupportMigr";

    public static void migrate(Context context, Platform platform, Domain domain, HSApiData hSApiData, HSStorage hSStorage) {
        VersionName versionName;
        String libraryVersion = hSStorage.getLibraryVersion();
        if (libraryVersion.length() > 0 && !libraryVersion.equals("7.6.3")) {
            VersionName versionName2 = new VersionName(AppEventsConstants.EVENT_PARAM_VALUE_NO);
            try {
                versionName = new VersionName(libraryVersion);
            } catch (NumberFormatException e) {
                HSLogger.e(TAG, "Error in creating SemVer: " + e);
                versionName = versionName2;
            }
            if (!versionName.isGreaterThanOrEqualTo(new VersionName("7.0.0"))) {
                LegacyUserDataMigrator legacyUserDataMigrator = new LegacyUserDataMigrator(HelpshiftContext.getCoreApi(), hSStorage, platform.getKVStore(), AndroidLegacyProfileDAO.getInstance(context), platform.getBackupDAO(), platform.getLegacyUserMigrationDataSource(), platform.getLegacyAnalyticsEventIDDAO(), versionName);
                SupportKVStoreMigrator supportKVStoreMigrator = new SupportKVStoreMigrator(hSStorage);
                legacyUserDataMigrator.backup(versionName);
                supportKVStoreMigrator.backup(versionName);
                hSApiData.clearETagsForFaqs();
                hSStorage.clearDatabase();
                legacyUserDataMigrator.dropProfileDB();
                platform.getConversationDAO().dropAndCreateDatabase();
                HelpshiftContext.getCoreApi().resetUsersSyncStatusAndStartSetupForActiveUser();
                platform.getKVStore().removeAllKeys();
                legacyUserDataMigrator.restore();
                supportKVStoreMigrator.restore();
                domain.getUserManagerDM().getActiveUserSetupDM().startSetup();
            } else {
                fixDuplicateConversations(platform, domain, versionName);
                updateRejectConversations(platform, domain, versionName);
                removeConfigApiEtag(platform, versionName);
            }
        }
        hSStorage.clearLegacySearchIndexFile();
        deleteDBLockFilesOnSDKMigration(context);
        if ("7.6.3".equals(libraryVersion)) {
            return;
        }
        hSStorage.setLibraryVersion("7.6.3");
    }

    private static void removeConfigApiEtag(Platform platform, VersionName versionName) {
        if (versionName.isLessThanOrEqualTo(new VersionName("7.5.0"))) {
            platform.getNetworkRequestDAO().removeETag(NetworkConstants.SUPPORT_CONFIG_ROUTE);
        }
    }

    private static void updateRejectConversations(Platform platform, Domain domain, VersionName versionName) {
        if (versionName.isGreaterThanOrEqualTo(new VersionName("7.0.0")) && versionName.isLessThanOrEqualTo(new VersionName("7.1.0"))) {
            ConversationDAO conversationDAO = platform.getConversationDAO();
            List<UserDM> allUsers = domain.getUserManagerDM().getAllUsers();
            if (ListUtils.isEmpty(allUsers)) {
                return;
            }
            for (UserDM userDM : allUsers) {
                List<Conversation> conversationsWithoutMessages = conversationDAO.readConversationsWithoutMessages(userDM.getLocalId().longValue());
                if (!ListUtils.isEmpty(conversationsWithoutMessages)) {
                    for (Conversation conversation : conversationsWithoutMessages) {
                        if (conversation.state == IssueState.REJECTED && !conversation.isStartNewConversationClicked) {
                            conversation.userLocalId = userDM.getLocalId().longValue();
                            domain.getConversationInboxManagerDM().getConversationInboxDM(userDM).conversationManager.setStartNewConversationButtonClicked(conversation, true, true);
                        }
                    }
                }
            }
        }
    }

    private static void fixDuplicateConversations(Platform platform, Domain domain, VersionName versionName) {
        if (versionName.isGreaterThanOrEqualTo(new VersionName("7.0.0"))) {
            List<UserDM> allUsers = domain.getUserManagerDM().getAllUsers();
            ConversationDAO conversationDAO = platform.getConversationDAO();
            HashSet hashSet = new HashSet();
            HashSet hashSet2 = new HashSet();
            for (UserDM userDM : allUsers) {
                if (domain.getConversationInboxManagerDM().getConversationInboxDM(userDM).getActiveConversationFromStorage() != null) {
                    List<Conversation> conversationsWithoutMessages = conversationDAO.readConversationsWithoutMessages(userDM.getLocalId().longValue());
                    if (ListUtils.isEmpty(conversationsWithoutMessages)) {
                        continue;
                    } else {
                        for (Conversation conversation : conversationsWithoutMessages) {
                            boolean z = !StringUtils.isEmpty(conversation.preConversationServerId) && hashSet2.contains(conversation.preConversationServerId);
                            boolean z2 = !StringUtils.isEmpty(conversation.serverId) && hashSet.contains(conversation.serverId);
                            if (z || z2) {
                                conversationDAO.dropAndCreateDatabase();
                                HelpshiftContext.getCoreApi().resetUsersSyncStatusAndStartSetupForActiveUser();
                                return;
                            } else {
                                if (!StringUtils.isEmpty(conversation.preConversationServerId)) {
                                    hashSet2.add(conversation.preConversationServerId);
                                }
                                if (!StringUtils.isEmpty(conversation.serverId)) {
                                    hashSet.add(conversation.serverId);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    private static void deleteDBLockFilesOnSDKMigration(Context context) {
        try {
            File file = new File(context.getFilesDir() + File.separator + "__hs_supportkvdb_lock");
            if (file.exists()) {
                file.delete();
            }
            File file2 = new File(context.getFilesDir() + File.separator + "__hs_kvdb_lock");
            if (file2.exists()) {
                file2.delete();
            }
            File externalStoragePublicDirectory = Environment.getExternalStoragePublicDirectory(".backups/" + context.getPackageName() + "/helpshift/databases/");
            if (externalStoragePublicDirectory == null || !externalStoragePublicDirectory.canWrite()) {
                return;
            }
            File file3 = new File(externalStoragePublicDirectory, "__hs__db_profiles");
            if (file3.canWrite()) {
                file3.delete();
            }
            File file4 = new File(externalStoragePublicDirectory, "__hs__kv_backup");
            if (file4.canWrite()) {
                file4.delete();
            }
        } catch (Exception e) {
            HSLogger.e(TAG, "Error on deleting lock file: " + e);
        }
    }
}
