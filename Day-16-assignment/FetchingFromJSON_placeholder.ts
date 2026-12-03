class Geo {
    constructor(public lat?: string, public lng?: string) {}

    getGeoInfo(): string {
        return `Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}

class Address {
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

class Company {
    constructor(public name?: string, public catchPhrase?: string, public bs?: string) {}

    getCompanyInfo(): string {
        return `Company: ${this.name}, CatchPhrase: ${this.catchPhrase}, BS: ${this.bs}`;
    }
}

class User {
    

     
    constructor(
        public id?: number,
        public name?: string,
        public username?: string,
        public email?: string,
        public address?: Address,
        public phone?: string,
        public website?: string,
        public company?: Company
    ) {}
     
    getUserInfo(): string {
        return `User: ${this.name} (${this.username}), Email: ${this.email}, Phone: ${this.phone}, Website: ${this.website}, 
        Address: ${this.address?.getAddressInfo()}, 
        Company: ${this.company?.getCompanyInfo()}`;
    }
}

// Example usage
const geo = new Geo("-37.3159", "81.1496");
const address = new Address("Kulas Light", "Apt. 556", "Gwenborough", "92998-3874", geo);
const company = new Company("Romaguera-Crona", "Multi-layered client-server neural-net", "harness real-time e-markets");

const user = new User(
    1,
    "Leanne Graham",
    "Bret",
    "Sincere@april.biz",
    address,
    "1-770-736-8031 x56442",
    "hildegard.org",
    company
);

console.log(user.getUserInfo());

class Post {
    constructor(
        public userId?: number,
        public id?: number,
        public title?: string,
        public body?: string
    ) {}

    getPostInfo(): string {
        return `Post ID: ${this.id}, User ID: ${this.userId}, Title: ${this.title}, Body: ${this.body}`;
    }
}

class _Comment {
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

class Album {
    constructor(public albumId?: number, public title?: string, public userId?: number) {}

    getAlbumInfo(): string {
        return `Album ID: ${this.albumId}, Title: ${this.title}, User ID: ${this.userId}`;
    }
}


class Photo {
    constructor(public photoId?: number, public albumId?: number, public url?: string) {}

    getPhotoInfo(): string {
        return `Photo ID: ${this.photoId}, Album ID: ${this.albumId}, URL: ${this.url}`;
    }
}


class Todo {
    constructor(public todoId?: number, public title?: string, public completed?: boolean) {}

    getTodoInfo(): string {
        return `Todo ID: ${this.todoId}, Title: ${this.title}, Completed: ${this.completed}`;
    }
}


// Example usage
// Generic method to fetch all objects or a single object
async function fetchFromApi<T>(endpoint: string, id?: number): Promise<T> {
    const url = id ? `${endpoint}/${id}` : endpoint; // Append ID if provided
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`Failed to fetch data from ${url}: ${response.statusText}`);
    }
    return response.json()   ;
}

// Example usage
(async () => {
    try {
        // Fetch all Users
        const userEndpoint = "https://jsonplaceholder.typicode.com/users";
        const users: User[] = await fetchFromApi<User[]>(userEndpoint);
        
        console.log("All Users:", JSON.stringify(users,null,5));

        // // Fetch a single User by ID
        const singleUserId = 1;
        const singleUser: User = await fetchFromApi<User>(userEndpoint, singleUserId);
        console.log(`User with ID ${singleUserId}:`, singleUser);

        // Fetch all Posts
        const postEndpoint = "https://jsonplaceholder.typicode.com/posts";
        const posts: Post[] = await fetchFromApi<Post[]>(postEndpoint);
        console.log("All Posts:", posts);

        // Fetch a single Post by ID
        const singlePostId = 1;
        const singlePost: Post = await fetchFromApi<Post>(postEndpoint, singlePostId);
        console.log(`Post with ID ${singlePostId}:`, singlePost);

        // Fetch all Comments
        const commentEndpoint = "https://jsonplaceholder.typicode.com/comments";
        const comments: Comment[] = await fetchFromApi<Comment[]>(commentEndpoint);
        console.log("All Comments:", comments);

        // Fetch a single Comment by ID
        const singleCommentId = 1;
        const singleComment: Comment = await fetchFromApi<Comment>(commentEndpoint, singleCommentId);
        console.log(`Comment with ID ${singleCommentId}:`, singleComment);

        // Fetch all Photos
        const photoEndpoint = "https://jsonplaceholder.typicode.com/photos";
        const photos: Photo[] = await fetchFromApi<Photo[]>(photoEndpoint);
        console.log("All Photos:", photos);

        // Fetch a single Photo by ID
        const singlePhotoId = 1;
        const singlePhoto: Photo = await fetchFromApi<Photo>(photoEndpoint, singlePhotoId);
        console.log(`Photo with ID ${singlePhotoId}:`, singlePhoto);

        // Fetch all Todos
        const todoEndpoint = "https://jsonplaceholder.typicode.com/todos";
        const todos: Todo[] = await fetchFromApi<Todo[]>(todoEndpoint);
        console.log("All Todos:", todos);

        // Fetch a single Todo by ID
        const singleTodoId = 1;
        const singleTodo: Todo = await fetchFromApi<Todo>(todoEndpoint, singleTodoId);
        console.log(`Todo with ID ${singleTodoId}:`, singleTodo);

        // Fetch all Albums
        const albumEndpoint = "https://jsonplaceholder.typicode.com/albums";
        const albums: Album[] = await fetchFromApi<Album[]>(albumEndpoint);
        console.log("All Albums:", albums);

        // Fetch a single Album by ID
        const singleAlbumId = 1;
        const singleAlbum: Album = await fetchFromApi<Album>(albumEndpoint, singleAlbumId);
        console.log(`Album with ID ${singleAlbumId}:`, singleAlbum);
    } catch (error) {
        console.error("Error fetching data:", error);
    }
})();