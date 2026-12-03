
export class Todo {
    constructor(public Id?: number,public UserId?:number, public title?: string, public completed?: boolean) {}

    getTodoInfo(): string {
        return `Todo ID: ${this.Id}, User Id: ${this.UserId} Title: ${this.title}, Completed: ${this.completed}`;
    }
}
