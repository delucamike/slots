package com.helpshift.support.adapters;

import android.support.v7.widget.RecyclerView;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import com.helpshift.R;
import com.helpshift.support.flows.Flow;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class FlowListAdapter extends RecyclerView.Adapter<ViewHolder> {
    private List<Flow> flows;
    private View.OnClickListener onClickListener;

    public FlowListAdapter(List<Flow> list, View.OnClickListener onClickListener) {
        this.flows = list;
        this.onClickListener = onClickListener;
    }

    @Override // android.support.v7.widget.RecyclerView.Adapter
    public ViewHolder onCreateViewHolder(ViewGroup viewGroup, int i) {
        TextView textView = (TextView) LayoutInflater.from(viewGroup.getContext()).inflate(R.layout.hs__simple_list_item_1, viewGroup, false);
        textView.setOnClickListener(this.onClickListener);
        return new ViewHolder(textView);
    }

    @Override // android.support.v7.widget.RecyclerView.Adapter
    public void onBindViewHolder(ViewHolder viewHolder, int i) {
        String label;
        Flow flow = this.flows.get(i);
        if (flow.getLabelResId() != 0) {
            label = viewHolder.textView.getResources().getString(flow.getLabelResId());
        } else {
            label = flow.getLabel();
        }
        viewHolder.textView.setText(label);
        viewHolder.textView.setTag(Integer.valueOf(i));
    }

    @Override // android.support.v7.widget.RecyclerView.Adapter
    public int getItemCount() {
        return this.flows.size();
    }

    protected static class ViewHolder extends RecyclerView.ViewHolder {
        TextView textView;

        public ViewHolder(TextView textView) {
            super(textView);
            this.textView = textView;
        }
    }
}
