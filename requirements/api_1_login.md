# REST API :: Login

## System flow
1. Client sends login request with username and password to the server.
2. Server validates the username and password.
3. If valid, server responds with a token.
   3.1 check username and password(SHA256) from database
   3.2 generate token if credentials are valid
   3.3 send token in response
4. If invalid, server responds with an error message.

## JWT Token format
- Header: contains information about the type of token (JWT)
- Payload: contains the claims (e.g., user ID, expiration time)
  - Add `province_id` from user tables
  - Add `district_id` from user tables
  - Add `role` from user tables (admin, user)
- Signature: used to verify the token's integrity

## Roles
- `admin`: has administrative privileges
   - Table user.admintrationlevel=0
- `user`: has standard user privileges
   - Level 1 : user.admintrationlevel=1 => return province_id (user.area_of_responsibility) in token
   - Level 2 : user.admintrationlevel=2 => return district_id (user.area_of_responsibility) in token

## Tables
### user
| Column | Type | Description |
|--------|------|-------------|
| id | int | User ID |
| username | varchar | Username |
| password | varchar | Password |
| firstname | varchar | First name |
| last_name | varchar | Last name |
| province | int | Province ID |
| district | int | District ID |
| admintrationlevel | number | 0=all, 1=province, 2=district |
| area_of_responsibility | int | Area of responsibility ID |

### admintrationlevel
| Column | Type | Description |
|--------|------|-------------|
| id | int | Level ID |
| name | varchar | Level name |

## Endpoint
`POST /api/v1/login`

## Request Body
```json
{
  "username": "string",
  "password": "string"
}
```

## Response
### Success (200)
```json
{
  "token": "string"
}
```

### Failure (401)
```json
{
  "error": "Invalid username or password"
}
```