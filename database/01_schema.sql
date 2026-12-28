CREATE DATABASE IF NOT EXISTS minikyc CHARACTER SET utf8mb4;
USE minikyc;

CREATE TABLE IF NOT EXISTS customers (
    id         BIGINT AUTO_INCREMENT PRIMARY KEY,
    email      VARCHAR(254) NOT NULL UNIQUE,
    created_at DATETIME(3)  NOT NULL
);

CREATE TABLE IF NOT EXISTS onboarding_requests (
    id          BIGINT AUTO_INCREMENT PRIMARY KEY,
    customer_id BIGINT      NOT NULL,
    status      VARCHAR(20) NOT NULL,
    created_at  DATETIME(3) NOT NULL,
    FOREIGN KEY (customer_id) REFERENCES customers (id)
);

CREATE TABLE IF NOT EXISTS extracted_documents (
    id              BIGINT AUTO_INCREMENT PRIMARY KEY,
    request_id      BIGINT       NOT NULL UNIQUE,
    full_name       VARCHAR(200) NOT NULL,
    document_number VARCHAR(20)  NOT NULL,
    document_type   VARCHAR(20)  NULL,
    ocr_confidence  DECIMAL(5,2) NOT NULL,
    FOREIGN KEY (request_id) REFERENCES onboarding_requests (id)
);