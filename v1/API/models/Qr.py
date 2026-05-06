from pydantic import BaseModel
from sqlalchemy import Column, Integer, String
from sqlalchemy.ext.declarative import declarative_base

Base = declarative_base()

class Qr(Base):
    __tablename__ = 'qrs'
    id = Column(String(255), primary_key=True)
    codeSAP = Column(String(255))
    serial = Column(Integer, nullable=False, default=1)
    year = Column(String(255))
    revision = Column(String(255), nullable=False, default='0')
    supSAP = Column(String(255))

class QrSchema(BaseModel):
    id: str | None = None
    codeSAP: str
    serial: int | None = None
    year: str
    revision: str | None = '0'
    supSAP: str
    class Config:
        from_attributes = True