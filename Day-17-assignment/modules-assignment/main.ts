import { User } from "./user";
import { Post } from "./post";
import { Comment } from "./comment";
import { Photo } from "./photo";
import { Todo } from "./todo";
import { Album } from "./album";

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
        // const singleUserId = 1;
        // const singleUser: User = await fetchFromApi<User>(userEndpoint, singleUserId);
        // console.log(`User with ID ${singleUserId}:`, singleUser);

        // // Fetch all Posts
        // const postEndpoint = "https://jsonplaceholder.typicode.com/posts";
        // const posts: Post[] = await fetchFromApi<Post[]>(postEndpoint);
        // console.log("All Posts:", posts);

        // // Fetch a single Post by ID
        // const singlePostId = 1;
        // const singlePost: Post = await fetchFromApi<Post>(postEndpoint, singlePostId);
        // console.log(`Post with ID ${singlePostId}:`, singlePost);

        // // Fetch all Comments
        // const commentEndpoint = "https://jsonplaceholder.typicode.com/comments";
        // const comments: Comment[] = await fetchFromApi<Comment[]>(commentEndpoint);
        // console.log("All Comments:", comments);

        // // Fetch a single Comment by ID
        // const singleCommentId = 1;
        // const singleComment: Comment = await fetchFromApi<Comment>(commentEndpoint, singleCommentId);
        // console.log(`Comment with ID ${singleCommentId}:`, singleComment);

        // // Fetch all Photos
        // const photoEndpoint = "https://jsonplaceholder.typicode.com/photos";
        // const photos: Photo[] = await fetchFromApi<Photo[]>(photoEndpoint);
        // console.log("All Photos:", photos);

        // // Fetch a single Photo by ID
        // const singlePhotoId = 1;
        // const singlePhoto: Photo = await fetchFromApi<Photo>(photoEndpoint, singlePhotoId);
        // console.log(`Photo with ID ${singlePhotoId}:`, singlePhoto);

        // // Fetch all Todos
        // const todoEndpoint = "https://jsonplaceholder.typicode.com/todos";
        // const todos: Todo[] = await fetchFromApi<Todo[]>(todoEndpoint);
        // console.log("All Todos:", todos);

        // // Fetch a single Todo by ID
        // const singleTodoId = 1;
        // const singleTodo: Todo = await fetchFromApi<Todo>(todoEndpoint, singleTodoId);
        // console.log(`Todo with ID ${singleTodoId}:`, singleTodo);

        // // Fetch all Albums
        // const albumEndpoint = "https://jsonplaceholder.typicode.com/albums";
        // const albums: Album[] = await fetchFromApi<Album[]>(albumEndpoint);
        // console.log("All Albums:", albums);

        // // Fetch a single Album by ID
        // const singleAlbumId = 1;
        // const singleAlbum: Album = await fetchFromApi<Album>(albumEndpoint, singleAlbumId);
        // console.log(`Album with ID ${singleAlbumId}:`, singleAlbum);
    } catch (error) {
        console.error("Error fetching data:", error);
    }
})();