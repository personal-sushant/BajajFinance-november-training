export class Album {
    constructor(public Id?: number, public title?: string, public userId?: number) {}

    getAlbumInfo(): string {
        return `Album ID: ${this.Id}, Title: ${this.title}, User ID: ${this.userId}`;
    }
}
