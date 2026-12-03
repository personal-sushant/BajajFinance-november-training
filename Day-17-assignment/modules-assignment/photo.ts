export class Photo {
    constructor(public photoId?: number, public albumId?: number, public url?: string) {}

    getPhotoInfo(): string {
        return `Photo ID: ${this.photoId}, Album ID: ${this.albumId}, URL: ${this.url}`;
    }
}
