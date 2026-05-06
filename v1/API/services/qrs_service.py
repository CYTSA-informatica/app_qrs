from models.Qr import Qr, QrSchema
from sqlalchemy.orm import sessionmaker
from sqlalchemy import create_engine
import os
import pymysql
from dotenv import load_dotenv

load_dotenv()

MYSQL_USER = os.getenv("MYSQL_USER")
MYSQL_PASSWORD = os.getenv("MYSQL_PASSWORD")
MYSQL_HOST = os.getenv("MYSQL_HOST")
MYSQL_PORT = os.getenv("MYSQL_PORT")
MYSQL_DATABASE = os.getenv("MYSQL_DATABASE")
engine = create_engine(f'mysql+pymysql://{MYSQL_USER}:{MYSQL_PASSWORD}@{MYSQL_HOST}:{MYSQL_PORT}/{MYSQL_DATABASE}')
SessionLocal = sessionmaker(bind=engine, expire_on_commit=False)


def get_all_qrs():
    session = None
    try:
        session = SessionLocal()
        qrs = session.query(Qr).all()
        return [QrSchema.model_validate(qr) for qr in qrs]
    except Exception as e:
        print(f"Error retrieving all qrs: {e}")
        return []
    finally:
        if session:
            session.close()


def get_qr_by_id(id):
    session = None
    try:
        session = SessionLocal()
        result = session.query(Qr).filter_by(id=id).first()
        return QrSchema.model_validate(result) if result else None
    except Exception as e:
        print(f"Error retrieving qr by id: {e}")
        return {"error": "Error retrieving qr by id", "details": str(e)}


def get_qr_by_cod_ser(codeSAP, serial):
    session = None
    try:
        session = SessionLocal()
        result = session.query(Qr).filter_by(codeSAP=codeSAP, serial=serial).first()
        return QrSchema.model_validate(result) if result else None
    except Exception as e:
        print(f"Error retrieving qr by codeSAP and serial: {e}")
        return {"error": "Error retrieving qr by codeSAP and serial", "details": str(e)}

def get_qr_by_codeSAP_ordered(codeSAP):
    session = None
    try:
        session = SessionLocal()
        result = session.query(Qr).filter_by(codeSAP=codeSAP).order_by(Qr.serial.desc()).all()
        return [QrSchema.model_validate(qr) for qr in result]
    except Exception as e:
        print(f"Error retrieving qr by codeSAP ordered: {e}")
        return {"error": "Error retrieving qr by codeSAP ordered", "details": str(e)}

def create_qr(qr_schema):
    session = None
    try:
        session = SessionLocal()
        qr_data = qr_schema.model_dump()
        qr = Qr(**qr_data)
        session.add(qr)
        session.commit()
        session.refresh(qr)
        data = qr.__dict__.copy()
        data.pop('_sa_instance_state', None)
        result = QrSchema(**data)
        return result
    except Exception as e:
        if hasattr(e, 'orig') and isinstance(e.orig, pymysql.err.IntegrityError):
            if 'Duplicate entry' in str(e.orig):
                return {"error": "El qr ya existe en la base de datos."}
        print(f"Error creating qr: {e}")
        return {"error": "Error creating qr", "details": str(e)}
    finally:
        if session:
            session.close()


def update_qr(id, qr):
    session = None
    try:
        session = SessionLocal()
        existing_qr = session.query(Qr).filter_by(id=id).first()
        if existing_qr:
            existing_qr.codeSAP = qr.codeSAP
            existing_qr.serial = qr.serial
            existing_qr.year = qr.year
            existing_qr.revision = qr.revision
            existing_qr.supSAP = qr.supSAP
            session.commit()
            session.refresh(existing_qr)
            return QrSchema.model_validate(existing_qr)
        return None
    except Exception as e:
        print(f"Error updating qr: {e}")
        return {"error": "Error updating qr", "details": str(e)}
    finally:
        if session:
            session.close()


def delete_qr(id):
    session = None
    try:
        session = SessionLocal()
        existing_qr = session.query(Qr).filter_by(id=id).first()
        if existing_qr:
            session.delete(existing_qr)
            session.commit()
            return True
        return False
    except Exception as e:
        print(f"Error deleting qr: {e}")
        return {"error": "Error deleting qr", "details": str(e)}
    finally:
        if session:
            session.close()
