# IMS Backend API Documentation

Base URL: `http://localhost:8080`

## Table of Contents
- [Authentication](#authentication)
- [User Management](#user-management)
- [Posts](#posts)
- [Comments](#comments)
- [Dashboard](#dashboard)

---

## Authentication

### 1. Register User
**Endpoint:** `POST /auth/register`  
**Auth Required:** No  
**Description:** Register a new user account

**Request Body:**
```json
{
  "username": "string",          // Required, 3-30 characters
  "password": "string",          // Required, 6-100 characters
  "firstName": "string",
  "lastName": "string",
  "email": "string",             // Required, must be @infinite.com email
  "phoneNumber": 1234567890,     // Positive number
  "roles": [
    {
      "roleName": "USER"         // or "ADMIN"
    }
  ]
}
```

**Response (201 Created):**
```json
{
  "status": "CREATED",
  "message": "User registered successfully",
  "data": {
    "id": 1,
    "username": "string",
    "firstName": "string",
    "lastName": "string",
    "email": "string",
    "phoneNumber": 1234567890,
    "roles": [
      {
        "id": 1,
        "roleName": "USER"
      }
    ]
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 2. Login
**Endpoint:** `POST /auth/login`  
**Auth Required:** No  
**Description:** Authenticate user and receive JWT token

**Request Body:**
```json
{
  "username": "string",    // Required
  "password": "string"     // Required
}
```

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Login successful",
  "data": {
    "id": 1,
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "tokenType": "Bearer",
    "expiresIn": 86400000,
    "username": "string",
    "email": "string",
    "roles": ["USER"]        // Returns "USER" or "ADMIN" (not prefixed with ROLE_)
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

## User Management

### 3. Get All Users
**Endpoint:** `GET /api/users`  
**Auth Required:** Yes (Admin only)  
**Headers:** `Authorization: Bearer {token}`

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Users retrieved successfully",
  "data": [
    {
      "id": 1,
      "username": "string",
      "firstName": "string",
      "lastName": "string",
      "email": "string",
      "phoneNumber": 1234567890,
      "roles": [
        {
          "id": 1,
          "roleName": "USER"
        }
      ]
    }
  ],
  "timestamp": "2025-11-30T10:00:00"
}
```

---

## Posts

### 4. Create Post
**Endpoint:** `POST /api/posts`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`

**Request Body:**
```json
{
  "title": "string",               // Required, max 255 characters
  "content": "string",             // Required
  "type": "ISSUE"                  // Required: ISSUE, COMPLAINT, ANNOUNCEMENT, or GENERAL
}
```

**Response (201 Created):**
```json
{
  "status": "CREATED",
  "message": "Post created successfully",
  "data": {
    "id": 1,
    "title": "string",
    "content": "string",
    "type": "ISSUE",
    "status": "PENDING_APPROVAL",
    "createdByUsername": "string",
    "createdById": 1,
    "createdAt": "2025-11-30T10:00:00",
    "updatedAt": "2025-11-30T10:00:00",
    "submittedAt": "2025-11-30T10:00:00",
    "resolvedAt": null
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 5. Get All Posts
**Endpoint:** `GET /api/posts?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Behavior:**
- **Admin:** Can view all posts regardless of status
- **Regular User:** Can only view APPROVED posts

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Posts fetched successfully",
  "data": [
    {
      "id": 1,
      "title": "string",
      "content": "string",
      "type": "ISSUE",
      "status": "PENDING_APPROVAL",
      "createdByUsername": "string",
      "createdById": 1,
      "createdAt": "2025-11-30T10:00:00",
      "updatedAt": "2025-11-30T10:00:00",
      "submittedAt": "2025-11-30T10:00:00",
      "resolvedAt": null
    }
  ],
  "pagination": {
    "pageNumber": 0,
    "pageSize": 10,
    "totalElements": 50,
    "totalPages": 5,
    "last": false
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 6. Get Posts by Tag
**Endpoint:** `GET /api/posts/tag/{tag}?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `tag`: ISSUE, COMPLAINT, ANNOUNCEMENT, or GENERAL
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Behavior:**
- **Admin:** Can view all posts with the specified tag (any status)
- **Regular User:** Can only view APPROVED posts with the specified tag

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Posts fetched successfully by tag",
  "data": [...],
  "pagination": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 7. Get Posts by Status
**Endpoint:** `GET /api/posts/status/{status}?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `status`: PENDING_APPROVAL, APPROVED, REJECTED, or RESOLVED
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Behavior:**
- **Admin:** Returns posts with the specified status
- **Regular User:** Always returns APPROVED posts only (ignores the requested status parameter for security)

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Posts fetched successfully by status",
  "data": [...],
  "pagination": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 8. Get Posts by User
**Endpoint:** `GET /api/posts/user/{userId}?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `userId`: User ID (Long)
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Behavior:**
- **Admin:** Can view all posts by the specified user (any status)
- **Regular User:** Can only view APPROVED posts by the specified user

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Posts fetched successfully by user",
  "data": [...],
  "pagination": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 9. Get User Posts by Status
**Endpoint:** `GET /api/posts/user/{userId}/status/{status}?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `userId`: User ID (Long)
- `status`: PENDING_APPROVAL, APPROVED, REJECTED, or RESOLVED
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Authorization:**
- Only the user themselves (userId matches authenticated user) OR admin can access
- Returns error if unauthorized: "You can only view your own posts"

**Use Cases:**
- User viewing their own pending posts
- Admin viewing any user's posts filtered by status
- User dashboard showing status-specific posts

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Posts fetched successfully",
  "data": [
    {
      "id": 1,
      "title": "string",
      "content": "string",
      "type": "ISSUE",
      "status": "PENDING_APPROVAL",
      "createdByUsername": "string",
      "createdById": 1,
      "createdAt": "2025-11-30T10:00:00",
      "updatedAt": "2025-11-30T10:00:00",
      "submittedAt": "2025-11-30T10:00:00",
      "resolvedAt": null
    }
  ],
  "pagination": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

**Error Response (400 Bad Request):**
```json
{
  "status": "BAD_REQUEST",
  "message": "You can only view your own posts",
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 10. Get Post by ID
**Endpoint:** `GET /api/posts/{id}`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Post ID (Long)

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Post fetched successfully",
  "data": {
    "id": 1,
    "title": "string",
    "content": "string",
    "type": "ISSUE",
    "status": "PENDING_APPROVAL",
    "createdByUsername": "string",
    "createdById": 1,
    "createdAt": "2025-11-30T10:00:00",
    "updatedAt": "2025-11-30T10:00:00",
    "submittedAt": "2025-11-30T10:00:00",
    "resolvedAt": null
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 11. Update Post
**Endpoint:** `PUT /api/posts/{id}`  
**Auth Required:** Yes (Owner or Admin)  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Post ID (Long)

**Request Body:**
```json
{
  "title": "string",
  "content": "string",
  "type": "ISSUE"
}
```

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Post updated successfully",
  "data": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 12. Update Post Status
**Endpoint:** `PATCH /api/posts/{id}/status`  
**Auth Required:** Yes (Admin only)  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Post ID (Long)

**Request Body:**

**For Approving/Resolving:**
```json
{
  "status": "APPROVED"
}
```

**For Rejecting (rejection reason required):**
```json
{
  "status": "REJECTED",
  "rejectionReason": "This post violates community guidelines. Please review our posting rules."
}
```

**Validation Rules:**
- `rejectionReason` is **required** when `status` is `REJECTED`
- `rejectionReason` is **optional** for other statuses
- If status is changed from `REJECTED` to another status, the rejection reason is automatically cleared

**Response (200 OK - Approved):**
```json
{
  "status": "OK",
  "message": "Post status updated successfully",
  "data": {
    "id": 1,
    "title": "Sample Post",
    "content": "Post content...",
    "type": "ISSUE",
    "status": "APPROVED",
    "rejectionReason": null,
    "createdByUsername": "john_doe",
    "createdById": 5,
    "createdAt": "2025-12-01T10:00:00",
    "updatedAt": "2025-12-01T10:30:00",
    "submittedAt": "2025-12-01T10:00:00",
    "resolvedAt": null
  },
  "timestamp": "2025-12-01T10:30:00"
}
```

**Response (200 OK - Rejected):**
```json
{
  "status": "OK",
  "message": "Post status updated successfully",
  "data": {
    "id": 1,
    "title": "Sample Post",
    "content": "Post content...",
    "type": "ISSUE",
    "status": "REJECTED",
    "rejectionReason": "This post violates community guidelines. Please review our posting rules.",
    "createdByUsername": "john_doe",
    "createdById": 5,
    "createdAt": "2025-12-01T10:00:00",
    "updatedAt": "2025-12-01T10:30:00",
    "submittedAt": "2025-12-01T10:00:00",
    "resolvedAt": null
  },
  "timestamp": "2025-12-01T10:30:00"
}
```

**Error Response (400 Bad Request - Missing rejection reason):**
```json
{
  "status": "BAD_REQUEST",
  "message": "Rejection reason is required when rejecting a post",
  "timestamp": "2025-12-01T10:30:00"
}
```
---

### 13. Delete Post
**Endpoint:** `DELETE /api/posts/{id}`  
**Auth Required:** Yes (Owner or Admin)  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Post ID (Long)

**Response (204 No Content):**
```json
{
  "status": "NO_CONTENT",
  "message": "Post deleted successfully",
  "timestamp": "2025-11-30T10:00:00"
}
```

---

## Comments

### 14. Create Comment
**Endpoint:** `POST /api/posts/{postId}/comments`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `postId`: Post ID (Long)

**Request Body:**
```json
{
  "content": "string"
}
```

**Field Requirements:**
- `content`: Required, cannot be blank

**Response (201 Created):**
```json
{
  "status": "CREATED",
  "message": "Comment created successfully",
  "data": {
    "id": 1,
    "content": "string",
    "postId": 1,
    "createdById": 1,
    "createdByUsername": "string",
    "createdAt": "2025-11-30T10:00:00",
    "updatedAt": "2025-11-30T10:00:00"
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 15. Get Comments by Post
**Endpoint:** `GET /api/posts/{postId}/comments?page=0&size=10`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `postId`: Post ID (Long)
**Query Parameters:**
- `page` (optional, default: 0)
- `size` (optional, default: 10)

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Comments retrieved successfully",
  "data": [
    {
      "id": 1,
      "content": "string",
      "postId": 1,
      "createdById": 1,
      "createdByUsername": "string",
      "createdAt": "2025-11-30T10:00:00",
      "updatedAt": "2025-11-30T10:00:00"
    }
  ],
  "pagination": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 16. Get Comment by ID
**Endpoint:** `GET /api/comments/{id}`  
**Auth Required:** Yes  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Comment ID (Long)

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Comment retrieved successfully",
  "data": {
    "id": 1,
    "content": "string",
    "postId": 1,
    "createdById": 1,
    "createdByUsername": "string",
    "createdAt": "2025-11-30T10:00:00",
    "updatedAt": "2025-11-30T10:00:00"
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 17. Update Comment
**Endpoint:** `PUT /api/comments/{id}`  
**Auth Required:** Yes (Owner or Admin)  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Comment ID (Long)

**Request Body:**
```json
{
  "content": "string"
}
```

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Comment updated successfully",
  "data": {...},
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 18. Delete Comment
**Endpoint:** `DELETE /api/comments/{id}`  
**Auth Required:** Yes (Owner or Admin)  
**Headers:** `Authorization: Bearer {token}`  
**Path Parameters:**
- `id`: Comment ID (Long)

**Response (204 No Content):**
No body returned

---

## Dashboard

### 19. Get User Dashboard
**Endpoint:** `GET /api/dashboard/user/summary`  
**Auth Required:** Yes (Authenticated user)  
**Headers:** `Authorization: Bearer {token}`

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "User dashboard summary retrieved successfully",
  "data": {
    "totalPosts": 25,
    "activeIssues": 10,
    "resolvedIssues": 15,
    "totalComments": 50,
    "postsThisMonth": 5,
    "resolutionRate": 60.0
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

### 20. Get Admin Dashboard
**Endpoint:** `GET /api/dashboard/admin/summary`  
**Auth Required:** Yes (Admin only)  
**Headers:** `Authorization: Bearer {token}`

**Response (200 OK):**
```json
{
  "status": "OK",
  "message": "Admin dashboard summary retrieved successfully",
  "data": {
    "totalUsers": 100,
    "newUsersThisMonth": 15,
    "adminCount": 5,
    "totalPosts": 500,
    "postsThisMonth": 50,
    "pendingApprovals": 20,
    "resolvedCount": 300,
    "totalComments": 1000,
    "commentsThisMonth": 150,
    "avgCommentsPerPost": 2.0,
    "approvalRate": 85.5,
    "resolutionTimeHours": 48.5,
    "userEngagementRate": 75.0
  },
  "timestamp": "2025-11-30T10:00:00"
}
```

---

## Common Response Codes

- `200 OK` - Request successful
- `201 CREATED` - Resource created successfully
- `204 NO_CONTENT` - Request successful, no content to return
- `400 BAD_REQUEST` - Invalid request data
- `401 UNAUTHORIZED` - Authentication required or invalid token
- `403 FORBIDDEN` - Insufficient permissions
- `404 NOT_FOUND` - Resource not found
- `500 INTERNAL_SERVER_ERROR` - Server error

---

## Enums Reference

### PostTag
- `ISSUE`
- `COMPLAINT`
- `ANNOUNCEMENT`
- `GENERAL`

### PostStatus
- `PENDING_APPROVAL`
- `APPROVED`
- `REJECTED`
- `RESOLVED`

### Roles
- `USER`
- `ADMIN`

---

## Authentication Notes

1. All endpoints except `/auth/register` and `/auth/login` require authentication
2. Include the JWT token in the Authorization header: `Authorization: Bearer {token}`
3. Token expires after 24 hours (86400000 ms)
4. Admin-only endpoints will return 403 Forbidden if accessed by non-admin users
5. The login response returns role names without the "ROLE_" prefix (e.g., "USER" instead of "ROLE_USER")

---

## Validation Rules

### User Registration
- Username: 3-30 characters, must be unique
- Password: 6-100 characters
- Email: Must be a valid @infinite.com email address, must be unique
- Phone Number: Must be positive

### Post
- Title: Required, max 255 characters
- Content: Required
- Type: Required, must be valid PostTag enum value

### Comment
- Content: Required, cannot be blank
