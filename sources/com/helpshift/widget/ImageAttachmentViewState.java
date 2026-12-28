package com.helpshift.widget;

import com.helpshift.conversation.dto.ImagePickerFile;

/* JADX INFO: loaded from: classes.dex */
public class ImageAttachmentViewState extends HSBaseObservable {
    protected boolean clickable = true;
    protected ImagePickerFile imagePickerFile;

    public ImagePickerFile getImagePickerFile() {
        return this.imagePickerFile;
    }

    public String getImagePath() {
        return (this.imagePickerFile == null || this.imagePickerFile.filePath == null) ? "" : this.imagePickerFile.filePath;
    }

    public boolean isClickable() {
        return this.clickable;
    }

    @Override // com.helpshift.widget.HSBaseObservable
    protected void notifyInitialState() {
        notifyChange(this);
    }
}
