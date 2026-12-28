USE minikyc;

DROP PROCEDURE IF EXISTS sp_register_onboarding;

DELIMITER $$

CREATE PROCEDURE sp_register_onboarding(
    IN p_email           VARCHAR(254),
    IN p_full_name       VARCHAR(200),
    IN p_document_number VARCHAR(20),
    IN p_document_type   VARCHAR(20),
    IN p_ocr_confidence  DECIMAL(5,2)
)
BEGIN
    DECLARE v_customer_id BIGINT;
    DECLARE v_request_id  BIGINT;
    DECLARE v_now         DATETIME(3) DEFAULT UTC_TIMESTAMP(3);

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    INSERT INTO customers (email, created_at)
    VALUES (p_email, v_now)
    ON DUPLICATE KEY UPDATE id = LAST_INSERT_ID(id);
    SET v_customer_id = LAST_INSERT_ID();

    INSERT INTO onboarding_requests (customer_id, status, created_at)
    VALUES (v_customer_id, 'COMPLETED', v_now);
    SET v_request_id = LAST_INSERT_ID();

    INSERT INTO extracted_documents
        (request_id, full_name, document_number, document_type, ocr_confidence)
    VALUES
        (v_request_id, p_full_name, p_document_number, p_document_type, p_ocr_confidence);

    COMMIT;

    SELECT v_request_id AS RequestId, v_now AS CreatedAt;
END$$

DELIMITER ;