export class Geo {
    constructor(public lat?: string, public lng?: string) {}

    getGeoInfo(): string {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
