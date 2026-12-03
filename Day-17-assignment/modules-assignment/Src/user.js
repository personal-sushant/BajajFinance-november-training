export class User {
    constructor(id, name, username, email, address, phone, website, company) {
        this.id = id;
        this.name = name;
        this.username = username;
        this.email = email;
        this.address = address;
        this.phone = phone;
        this.website = website;
        this.company = company;
    }
    getUserInfo() {
        return `User: ${this.name} (${this.username}), Email: ${this.email}, Phone: ${this.phone}, Website: ${this.website}, 
        Address: ${this.address?.getAddressInfo()}, 
        Company: ${this.company?.getCompanyInfo()}`;
    }
}
//# sourceMappingURL=user.js.map