export class Post {
    constructor(
        public userId?: number,
        public id?: number,
        public title?: string,
        public body?: string
    ) {}

    getPostInfo(): string {
        return `Post ID: ${this.id}, User ID: ${this.userId}, Title: ${this.title}, Body: ${this.body}`;
    }
}