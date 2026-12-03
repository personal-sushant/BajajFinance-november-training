

export class Company {
    constructor(public name?: string, public catchPhrase?: string, public bs?: string) {}

    getCompanyInfo(): string {
        return `Company: ${this.name}, CatchPhrase: ${this.catchPhrase}, BS: ${this.bs}`;
    }
}
