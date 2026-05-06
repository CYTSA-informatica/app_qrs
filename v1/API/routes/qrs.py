from fastapi import APIRouter, HTTPException
from services import qrs_service
from models.Qr import QrSchema

router = APIRouter()

@router.get("/qrs")
def get_qrs() -> list[QrSchema]:
    return qrs_service.get_all_qrs()

@router.get("/qrs/{id}")
def get_qr(id: int) -> QrSchema:
    result = qrs_service.get_qr_by_id(id)
    if result is None:
        raise HTTPException(status_code=404, detail="QR no encontrado")
    if isinstance(result, dict) and result.get("error"):
        raise HTTPException(status_code=500, detail=result)
    return result
@router.get("/qrs/ser/{codeSAP}")
def get_qr_by_codeSAP(codeSAP: str) -> int:
    result = qrs_service.get_qr_by_codeSAP_ordered(codeSAP)
    if isinstance(result, dict) and result.get("error"):
        raise HTTPException(status_code=500, detail=result)
    return result[0].serial if result else 0
@router.get("/qrs/cod/{codeSAP}/{serial}")
def get_qr_by_cod_ser(codeSAP: str, serial: str) -> QrSchema:
    result = qrs_service.get_qr_by_cod_ser(codeSAP, serial)
    if result is None:
        raise HTTPException(status_code=404, detail="QR no encontrado")
    if isinstance(result, dict) and result.get("error"):
        raise HTTPException(status_code=500, detail=result)
    return result

@router.post("/qrs")
def create_qr(qr: QrSchema) -> QrSchema:
    result = qrs_service.create_qr(qr)
    if isinstance(result, dict) and result.get("error"):
        detail = str(result.get("error", "Error creating qr"))
        status_code = 409 if "existe" in detail.lower() else 500
        raise HTTPException(status_code=status_code, detail=result)
    return result

@router.put("/qrs/{id}")
def update_qr(id: int, qr: QrSchema) -> QrSchema:
    result = qrs_service.update_qr(id, qr)
    if result is None:
        raise HTTPException(status_code=404, detail="QR no encontrado")
    if isinstance(result, dict) and result.get("error"):
        raise HTTPException(status_code=500, detail=result)
    return result

@router.delete("/qrs/{id}")
def delete_qr(id: int):
    return qrs_service.delete_qr(id)
