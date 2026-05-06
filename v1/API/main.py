# uvicorn main:app --host 0.0.0.0 --port 8000 --reload

from fastapi import FastAPI, Depends
from fastapi.middleware.cors import CORSMiddleware
from security import issue_token_from_basic, verify_api_auth

app = FastAPI(
    dependencies=[Depends(verify_api_auth)]
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

@app.get("/")
def read_root():
    return {"message": "API running"}

@app.get("/health")
def health():
    return {"status": "ok"}


@app.post("/token")
def create_token(token_data: dict = Depends(issue_token_from_basic)):
    return token_data

from routes import qrs
app.include_router(qrs.router)