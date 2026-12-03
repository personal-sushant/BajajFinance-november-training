import { Geo } from "./geo";

export class Address {
    constructor(
        public street?: string,
        public suite?: string,
        public city?: string,
        public zipcode?: string,
        public geo?: Geo
    ) {}

    getAddressInfo(): string {
        return `Address: ${this.street}, ${this.suite}, ${this.city}, ${this.zipcode}, Geo: (${this.geo?.getGeoInfo()})`;
    }
}