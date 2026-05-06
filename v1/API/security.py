from datetime import datetime, timedelta, timezone
import os
import secrets

from dotenv import load_dotenv
from fastapi import Depends, HTTPException, status
from fastapi.security import (
    HTTPAuthorizationCredentials,
    HTTPBasic,
    HTTPBasicCredentials,
    HTTPBearer,
)
from jose import JWTError, jwt

load_dotenv()

API_USERNAME = os.getenv("API_USERNAME")
API_PASSWORD = os.getenv("API_PASSWORD")
SECRET_KEY = os.getenv("SECRET_KEY")
ALGORITHM = os.getenv("ALGORITHM")
ACCESS_TOKEN_EXPIRE_MINUTES = int(os.getenv("ACCESS_TOKEN_EXPIRE_MINUTES"))

basic_scheme = HTTPBasic(auto_error=False)
bearer_scheme = HTTPBearer(auto_error=False)


def _invalid_credentials() -> HTTPException:
    return HTTPException(
        status_code=status.HTTP_401_UNAUTHORIZED,
        detail="Credenciales invalidas.",
        headers={"WWW-Authenticate": "Basic, Bearer"},
    )


def _is_valid_basic(credentials: HTTPBasicCredentials | None) -> bool:
    if not credentials:
        return False

    username_ok = secrets.compare_digest(credentials.username, API_USERNAME)
    password_ok = secrets.compare_digest(credentials.password, API_PASSWORD)
    return username_ok and password_ok


def _is_valid_bearer(credentials: HTTPAuthorizationCredentials | None) -> bool:
    if not credentials:
        return False

    try:
        payload = jwt.decode(credentials.credentials, SECRET_KEY, algorithms=[ALGORITHM])
        sub = payload.get("sub")
        return isinstance(sub, str) and len(sub) > 0
    except JWTError:
        return False


def verify_api_auth(
    basic_credentials: HTTPBasicCredentials | None = Depends(basic_scheme),
    bearer_credentials: HTTPAuthorizationCredentials | None = Depends(bearer_scheme),
) -> dict:
    if _is_valid_basic(basic_credentials):
        return {"auth_type": "basic", "subject": API_USERNAME}

    if _is_valid_bearer(bearer_credentials):
        payload = jwt.decode(
            bearer_credentials.credentials,
            SECRET_KEY,
            algorithms=[ALGORITHM],
        )
        return {"auth_type": "bearer", "subject": payload.get("sub")}

    raise _invalid_credentials()


def _create_access_token(subject: str, expires_minutes: int = ACCESS_TOKEN_EXPIRE_MINUTES) -> str:
    expires_at = datetime.now(timezone.utc) + timedelta(minutes=expires_minutes)
    payload = {"sub": subject, "exp": expires_at}
    return jwt.encode(payload, SECRET_KEY, algorithm=ALGORITHM)


def issue_token_from_basic(
    credentials: HTTPBasicCredentials = Depends(HTTPBasic()),
) -> dict:
    if not _is_valid_basic(credentials):
        raise _invalid_credentials()

    return {
        "access_token": _create_access_token(API_USERNAME),
        "token_type": "bearer",
        "expires_in_minutes": ACCESS_TOKEN_EXPIRE_MINUTES,
    }
