from threading import Lock

import cv2
import numpy as np
from fastapi import FastAPI, File, HTTPException, UploadFile
from paddleocr import PaddleOCR

app = FastAPI()
ocr = PaddleOCR(
    text_detection_model_name="PP-OCRv5_mobile_det",
    text_recognition_model_name="latin_PP-OCRv5_mobile_rec",
    use_doc_orientation_classify=False,
    use_doc_unwarping=False,
    use_textline_orientation=False,
)
lock = Lock()


@app.post("/ocr")
def extract_text(file: UploadFile = File(...)):
    buffer = np.frombuffer(file.file.read(), np.uint8)
    image = cv2.imdecode(buffer, cv2.IMREAD_COLOR)
    if image is None:
        raise HTTPException(status_code=422, detail="Invalid image")

    with lock:
        result = ocr.predict(image)[0]

    lines = [
        {"text": text, "confidence": float(score)}
        for text, score in zip(result["rec_texts"], result["rec_scores"])
    ]
    if not lines:
        raise HTTPException(status_code=422, detail="No text found")

    return {"lines": lines}