package com.helpshift.support.fragments;

import android.os.Bundle;
import android.support.annotation.Nullable;
import android.support.v7.widget.LinearLayoutManager;
import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import com.helpshift.R;
import com.helpshift.constants.Tables;
import com.helpshift.support.FaqTagFilter;
import com.helpshift.support.adapters.SectionListAdapter;
import com.helpshift.support.contracts.FaqFlowViewParent;
import com.helpshift.support.contracts.FaqFragmentListener;
import java.util.ArrayList;

/* JADX INFO: loaded from: classes.dex */
public class SectionListFragment extends MainFragment {
    private RecyclerView sectionList;

    @Override // com.helpshift.support.fragments.MainFragment
    public boolean shouldRefreshMenu() {
        return false;
    }

    public static SectionListFragment newInstance(@Nullable Bundle bundle) {
        SectionListFragment sectionListFragment = new SectionListFragment();
        sectionListFragment.setArguments(bundle);
        return sectionListFragment;
    }

    public FaqFragmentListener getFaqFlowListener() {
        return ((FaqFlowViewParent) getParentFragment()).getFaqFlowListener();
    }

    @Override // android.support.v4.app.Fragment
    @Nullable
    public View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        return layoutInflater.inflate(R.layout.hs__section_list_fragment, viewGroup, false);
    }

    @Override // android.support.v4.app.Fragment
    public void onViewCreated(View view, Bundle bundle) {
        super.onViewCreated(view, bundle);
        final ArrayList parcelableArrayList = getArguments().getParcelableArrayList(Tables.SECTIONS);
        final FaqTagFilter faqTagFilter = (FaqTagFilter) getArguments().getSerializable("withTagsMatching");
        this.sectionList = (RecyclerView) view.findViewById(R.id.section_list);
        this.sectionList.setLayoutManager(new LinearLayoutManager(view.getContext()));
        this.sectionList.setAdapter(new SectionListAdapter(parcelableArrayList, new View.OnClickListener() { // from class: com.helpshift.support.fragments.SectionListFragment.1
            @Override // android.view.View.OnClickListener
            public void onClick(View view2) {
                String str = (String) view2.getTag();
                Bundle bundle2 = new Bundle();
                bundle2.putParcelableArrayList(Tables.SECTIONS, parcelableArrayList);
                bundle2.putString("sectionPublishId", str);
                bundle2.putSerializable("withTagsMatching", faqTagFilter);
                SectionListFragment.this.getFaqFlowListener().onSectionSelected(bundle2);
            }
        }));
    }

    @Override // android.support.v4.app.Fragment
    public void onDestroyView() {
        this.sectionList.setAdapter(null);
        this.sectionList = null;
        super.onDestroyView();
    }
}
