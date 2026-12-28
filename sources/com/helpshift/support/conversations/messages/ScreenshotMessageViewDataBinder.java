package com.helpshift.support.conversations.messages;

import android.content.Context;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.ProgressBar;
import android.widget.TextView;
import com.helpshift.R;
import com.helpshift.conversation.activeconversation.message.ScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.UIViewState;
import com.helpshift.support.util.Styles;
import com.helpshift.support.views.HSRoundedImageView;
import com.helpshift.util.TextUtils;

/* JADX INFO: loaded from: classes.dex */
public class ScreenshotMessageViewDataBinder extends MessageViewDataBinder<ViewHolder, ScreenshotMessageDM> {
    public ScreenshotMessageViewDataBinder(Context context) {
        super(context);
    }

    @Override // com.helpshift.support.conversations.messages.MessageViewDataBinder
    public ViewHolder createViewHolder(ViewGroup viewGroup) {
        return new ViewHolder(LayoutInflater.from(this.context).inflate(R.layout.hs__msg_screenshot_status, viewGroup, false));
    }

    @Override // com.helpshift.support.conversations.messages.MessageViewDataBinder
    public void bind(ViewHolder viewHolder, final ScreenshotMessageDM screenshotMessageDM) {
        String string;
        ViewHolder viewHolder2;
        int color;
        String string2;
        boolean z;
        boolean zIsEmpty;
        boolean z2;
        View.OnClickListener onClickListener;
        String filePath = screenshotMessageDM.getFilePath();
        int color2 = Styles.getColor(this.context, android.R.attr.textColorSecondary);
        boolean z3 = !TextUtils.isEmpty(filePath);
        float f = 0.5f;
        switch (screenshotMessageDM.state) {
            case UNSENT_RETRYABLE:
                string = this.context.getResources().getString(R.string.hs__sending_fail_msg);
                viewHolder2 = viewHolder;
                color = Styles.getColor(this.context, R.attr.hs__errorTextColor);
                string2 = this.context.getString(R.string.hs__user_failed_message_voice_over);
                z = true;
                zIsEmpty = false;
                z2 = false;
                break;
            case UNSENT_NOT_RETRYABLE:
                string = this.context.getResources().getString(R.string.hs__sending_fail_msg);
                color = Styles.getColor(this.context, R.attr.hs__errorTextColor);
                string2 = this.context.getString(R.string.hs__user_failed_message_voice_over);
                z = false;
                zIsEmpty = false;
                viewHolder2 = null;
                z2 = false;
                break;
            case SENDING:
                color = color2;
                string = this.context.getResources().getString(R.string.hs__sending_msg);
                string2 = this.context.getString(R.string.hs__user_sending_message_voice_over);
                z = false;
                zIsEmpty = true;
                viewHolder2 = null;
                z2 = false;
                break;
            case SENT:
                f = 1.0f;
                String subText = screenshotMessageDM.getSubText();
                zIsEmpty = TextUtils.isEmpty(filePath);
                string2 = this.context.getString(R.string.hs__user_sent_message_voice_over, screenshotMessageDM.getAccessbilityMessageTime());
                z2 = !zIsEmpty;
                viewHolder2 = null;
                color = color2;
                string = subText;
                z = false;
                break;
            default:
                color = color2;
                string2 = "";
                string = null;
                z = false;
                zIsEmpty = false;
                viewHolder2 = null;
                z2 = false;
                break;
        }
        UIViewState uiViewState = screenshotMessageDM.getUiViewState();
        viewHolder.roundedImageView.loadImage(filePath);
        viewHolder.roundedImageView.setAlpha(f);
        setViewVisibility(viewHolder.roundedImageView, z3);
        viewHolder.subText.setVisibility(0);
        if (uiViewState.isFooterVisible()) {
            viewHolder.subText.setText(string);
            viewHolder.subText.setTextColor(color);
        }
        setViewVisibility(viewHolder.subText, uiViewState.isFooterVisible());
        setViewVisibility(viewHolder.progress, zIsEmpty);
        setViewVisibility(viewHolder.retryButton, z);
        if (z) {
            viewHolder.retryButton.setOnClickListener(viewHolder2);
            onClickListener = null;
        } else {
            onClickListener = null;
            viewHolder.retryButton.setOnClickListener(null);
        }
        if (z2) {
            viewHolder.roundedImageView.setOnClickListener(new View.OnClickListener() { // from class: com.helpshift.support.conversations.messages.ScreenshotMessageViewDataBinder.1
                @Override // android.view.View.OnClickListener
                public void onClick(View view) {
                    ScreenshotMessageViewDataBinder.this.messageClickListener.onScreenshotMessageClicked(screenshotMessageDM);
                }
            });
        } else {
            viewHolder.roundedImageView.setOnClickListener(onClickListener);
        }
        viewHolder.messageLayout.setContentDescription(string2);
    }

    protected final class ViewHolder extends RecyclerView.ViewHolder implements View.OnClickListener {
        final View messageLayout;
        private final ProgressBar progress;
        final ImageView retryButton;
        final HSRoundedImageView roundedImageView;
        final TextView subText;

        ViewHolder(View view) {
            super(view);
            this.messageLayout = view.findViewById(R.id.user_image_message_layout);
            this.progress = (ProgressBar) view.findViewById(R.id.upload_attachment_progressbar);
            this.roundedImageView = (HSRoundedImageView) view.findViewById(R.id.user_attachment_imageview);
            this.subText = (TextView) view.findViewById(R.id.date);
            this.retryButton = (ImageView) view.findViewById(R.id.user_message_retry_button);
            Styles.setAccentColor(ScreenshotMessageViewDataBinder.this.context, this.progress.getIndeterminateDrawable());
        }

        @Override // android.view.View.OnClickListener
        public void onClick(View view) {
            if (ScreenshotMessageViewDataBinder.this.messageClickListener != null) {
                ScreenshotMessageViewDataBinder.this.messageClickListener.retryMessage(getAdapterPosition());
            }
        }
    }
}
