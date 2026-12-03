export class Todo {
    constructor(Id, UserId, title, completed) {
        this.Id = Id;
        this.UserId = UserId;
        this.title = title;
        this.completed = completed;
    }
    getTodoInfo() {
        return `Todo ID: ${this.Id}, User Id: ${this.UserId} Title: ${this.title}, Completed: ${this.completed}`;
    }
}
//# sourceMappingURL=todo.js.map