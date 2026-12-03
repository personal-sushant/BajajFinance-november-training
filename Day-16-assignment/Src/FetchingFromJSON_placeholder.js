"use strict";
class Geo {
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
    getGeoInfo() {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
class Address {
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
class Company {
    constructor(name, catchPhrase, bs) {
        this.name = name;
        this.catchPhrase = catchPhrase;
        this.bs = bs;
    }
    getCompanyInfo() {
        return `Company: ${this.name}, CatchPhrase: ${this.catchPhrase}, BS: ${this.bs}`;
    }
}
class User {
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
// Example usage
const geo = new Geo("-37.3159", "81.1496");
const address = new Address("Kulas Light", "Apt. 556", "Gwenborough", "92998-3874", geo);
const company = new Company("Romaguera-Crona", "Multi-layered client-server neural-net", "harness real-time e-markets");
const user = new User(1, "Leanne Graham", "Bret", "Sincere@april.biz", address, "1-770-736-8031 x56442", "hildegard.org", company);
console.log(user.getUserInfo());
class Post {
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
class _Comment {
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
class Album {
    constructor(albumId, title, userId) {
        this.albumId = albumId;
        this.title = title;
        this.userId = userId;
    }
    getAlbumInfo() {
        return `Album ID: ${this.albumId}, Title: ${this.title}, User ID: ${this.userId}`;
    }
}
class Photo {
    constructor(photoId, albumId, url) {
        this.photoId = photoId;
        this.albumId = albumId;
        this.url = url;
    }
    getPhotoInfo() {
        return `Photo ID: ${this.photoId}, Album ID: ${this.albumId}, URL: ${this.url}`;
    }
}
class Todo {
    constructor(todoId, title, completed) {
        this.todoId = todoId;
        this.title = title;
        this.completed = completed;
    }
    getTodoInfo() {
        return `Todo ID: ${this.todoId}, Title: ${this.title}, Completed: ${this.completed}`;
    }
}
// Example usage
// Generic method to fetch all objects or a single object
async function fetchFromApi(endpoint, id) {
    const url = id ? `${endpoint}/${id}` : endpoint; // Append ID if provided
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`Failed to fetch data from ${url}: ${response.statusText}`);
    }
    return response.json();
}
// Example usage
(async () => {
    try {
        // Fetch all Users
        const userEndpoint = "https://jsonplaceholder.typicode.com/users";
        const users = await fetchFromApi(userEndpoint);
        console.log("All Users:", JSON.stringify(users, null, 5));
        // // Fetch a single User by ID
        const singleUserId = 1;
        const singleUser = await fetchFromApi(userEndpoint, singleUserId);
        console.log(`User with ID ${singleUserId}:`, singleUser);
        // Fetch all Posts
        const postEndpoint = "https://jsonplaceholder.typicode.com/posts";
        const posts = await fetchFromApi(postEndpoint);
        console.log("All Posts:", posts);
        // Fetch a single Post by ID
        const singlePostId = 1;
        const singlePost = await fetchFromApi(postEndpoint, singlePostId);
        console.log(`Post with ID ${singlePostId}:`, singlePost);
        // Fetch all Comments
        const commentEndpoint = "https://jsonplaceholder.typicode.com/comments";
        const comments = await fetchFromApi(commentEndpoint);
        console.log("All Comments:", comments);
        // Fetch a single Comment by ID
        const singleCommentId = 1;
        const singleComment = await fetchFromApi(commentEndpoint, singleCommentId);
        console.log(`Comment with ID ${singleCommentId}:`, singleComment);
        // Fetch all Photos
        const photoEndpoint = "https://jsonplaceholder.typicode.com/photos";
        const photos = await fetchFromApi(photoEndpoint);
        console.log("All Photos:", photos);
        // Fetch a single Photo by ID
        const singlePhotoId = 1;
        const singlePhoto = await fetchFromApi(photoEndpoint, singlePhotoId);
        console.log(`Photo with ID ${singlePhotoId}:`, singlePhoto);
        // Fetch all Todos
        const todoEndpoint = "https://jsonplaceholder.typicode.com/todos";
        const todos = await fetchFromApi(todoEndpoint);
        console.log("All Todos:", todos);
        // Fetch a single Todo by ID
        const singleTodoId = 1;
        const singleTodo = await fetchFromApi(todoEndpoint, singleTodoId);
        console.log(`Todo with ID ${singleTodoId}:`, singleTodo);
        // Fetch all Albums
        const albumEndpoint = "https://jsonplaceholder.typicode.com/albums";
        const albums = await fetchFromApi(albumEndpoint);
        console.log("All Albums:", albums);
        // Fetch a single Album by ID
        const singleAlbumId = 1;
        const singleAlbum = await fetchFromApi(albumEndpoint, singleAlbumId);
        console.log(`Album with ID ${singleAlbumId}:`, singleAlbum);
    }
    catch (error) {
        console.error("Error fetching data:", error);
    }
})();
//# sourceMappingURL=FetchingFromJSON_placeholder.js.map