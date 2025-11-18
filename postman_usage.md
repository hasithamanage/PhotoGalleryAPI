## Postman Usage Documentation for PhotoGallery API

This document outlines the successful testing of the PhotoGallery RESTful API using Postman, covering all required CRUD (Create, Read, Update, Delete) operations.

### API Base URL

The API is running locally in the development environment. The base URL used for all requests below is:

`https://localhost:7138/api/Photo` (Note: The port number may vary, e.g., 7138)

---

### 1. CREATE Operation (POST)

Used to add a new Photo resource to the database.

| Detail | Value |
| :--- | :--- |
| **Method** | `POST` |
| **Endpoint** | `/api/Photo` |
| **Headers** | `Content-Type: application/json` |
| **Expected Status** | `201 Created` |

#### Request Body (Example)
*(A sample album with `Id: 1` was created in the database using SQL commands for testing purposes.)*

```json
{
  "name": "First Postman Test",
  "filePath": "images/test/001.jpg",
  "size": 4.5,
  "albumId": 1 
}
```

#### Verification

The response confirms success by returning a `201 Created` status and includes the newly assigned unique `Id` and an automatic `uploadDate`.

## :postbox: API response structure in Postman

![image info](./Kuvat/result(1).png)

---

### 2. READ Operations (GET)

Used to retrieve stored Photo resources.

#### A. Read All Photos

| Detail | Value |
| :--- | :--- |
| **Method** | `GET` |
| **Endpoint** | `/api/Photo` |
| **Expected Status** | `200 OK` |
| **Verification** | Response body contains a JSON array listing all created photos.

#### B. Read Photo by ID

| Detail | Value |
| :--- | :--- |
| **Method** | `GET` |
| **Endpoint** | `/api/Photo/{id}` (e.g., `/api/Photo/4`) |
| **Expected Status** | `200 OK` (if found) or `404 Not Found` |
| **Verification** | Response body contains a single JSON object with the specific photo details.

## :postbox: API response structure in Postman

![image info](./Kuvat/result(2).png)

---

### 3. UPDATE Operation (PUT)

Used to modify an existing Photo resource.

| Detail | Value |
| :--- | :--- |
| **Method** | `PUT` |
| **Endpoint** | `/api/Photo/{id}` (e.g., `/api/Photo/3`) |
| **Headers** | `Content-Type: application/json` |
| **Expected Status** | `204 No Content` |

#### Request Body (Example)

```json
{
  "id": 3, 
  "name": "Updated Photo 3", 
  "filePath": "images/test/update.jpg",
  "uploadDate": "2025-11-16T10:12:12.2328293",
  "size": 7.5, 
  "albumId": 1
}
```

## :postbox: API response structure in Postman

![image info](./Kuvat/result(3).png)

---

### 4. DELETE Operation (DELETE)

Used to remove a specific Photo resource.

| Detail | Value |
| :--- | :--- |
| **Method** | `DELETE` |
| **Endpoint** | `/api/Photo/{id}` (e.g., `/api/Photo/5`) |
| **Expected Status** | `204 No Content` |

#### Verification

A subsequent `GET /api/Photo/5` request returns a `404 Not Found` status code, confirming the resource was deleted.

## :postbox: API response structure in Postman

![image info](./Kuvat/result(4).png)


---

### 5. Search Bonus Functionality (GET)

Used to retrieve photos filtered by name or file path criteria.

| Detail | Value |
| :--- | :--- |
| **Method** | `GET` |
| **Endpoint** | `/api/Photo/search?criteria={term}` (e.g., `/api/Photo/search?criteria=Test`) |
| **Expected Status** | `200 OK` |
| **Verification** | Response body contains an array of photos where the name or file path matches the search term.


## :postbox: API response structure in Postman

![image info](./Kuvat/result(5).png)

