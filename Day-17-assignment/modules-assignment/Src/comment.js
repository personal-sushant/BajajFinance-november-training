export class Comment {
    constructor(postId, id, name, email, body) {
        this.postId = postId;
        this.id = id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    getCommentInfo() {
        return `Comment ID: ${this.id}, Post ID: ${this.postId}, Name: ${this.name}, Email: ${this.email}, Body: ${this.body}`;
    }
}
//# sourceMappingURL=comment.js.map