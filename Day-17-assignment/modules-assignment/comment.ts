
export class Comment {
    constructor(
        public postId?: number,
        public id?: number,
        public name?: string,
        public email?: string,
        public body?: string
    ) {}

    getCommentInfo(): string {
        return `Comment ID: ${this.id}, Post ID: ${this.postId}, Name: ${this.name}, Email: ${this.email}, Body: ${this.body}`;
    }
}