export class Address {
    constructor(street, suite, city, zipcode, geo) {
        this.street = street;
        this.suite = suite;
        this.city = city;
        this.zipcode = zipcode;
        this.geo = geo;
    }
    getAddressInfo() {
        return `Address: ${this.street}, ${this.suite}, ${this.city}, ${this.zipcode}, Geo: (${this.geo?.getGeoInfo()})`;
    }
}
//# sourceMappingURL=address.js.map