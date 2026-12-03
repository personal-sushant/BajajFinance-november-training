export class Post {
    constructor(userId, id, title, body) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    getPostInfo() {
        return `Post ID: ${this.id}, User ID: ${this.userId}, Title: ${this.title}, Body: ${this.body}`;
    }
}
//# sourceMappingURL=post.js.map