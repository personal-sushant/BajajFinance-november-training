export class Photo {
    constructor(photoId, albumId, url) {
        this.photoId = photoId;
        this.albumId = albumId;
        this.url = url;
    }
    getPhotoInfo() {
        return `Photo ID: ${this.photoId}, Album ID: ${this.albumId}, URL: ${this.url}`;
    }
}
//# sourceMappingURL=photo.js.map