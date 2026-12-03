export class Album {
    constructor(Id, title, userId) {
        this.Id = Id;
        this.title = title;
        this.userId = userId;
    }
    getAlbumInfo() {
        return `Album ID: ${this.Id}, Title: ${this.title}, User ID: ${this.userId}`;
    }
}
//# sourceMappingURL=album.js.map