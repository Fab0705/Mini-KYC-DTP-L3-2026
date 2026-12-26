# Mini KYC - Digital Onboarding
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![.NET](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Gemini](https://img.shields.io/badge/Gemini_Flash-8E75B2?style=for-the-badge&logo=googlegemini&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Railway](https://img.shields.io/badge/Railway-0B0D0E?style=for-the-badge&logo=railway&logoColor=white)

A full-stack proof of concept that automates identity verification for a digital bank's customer onboarding. Users enter their email and upload an image of their identity document, and an AI/OCR service extracts the key data, which is validated and stored with a timestamp. This replaces the manual document review done by an operator today.

> **Status:** Work in progress. The design is being defined before development.

## Features
Planned for the first version:

- Enter an email address and upload a JPG or PNG image of an identity document.
- Read the text of the document with OCR and organize it into structured fields with AI.
- Show the loading state and the extracted data, such as full name and document number.
- Store the email, the extracted data and a timestamp through a stored procedure.
- Show clear messages for unsupported files, blurry images and service failures.

## Tech Stack and Justification
| Layer | Technology | Why |
|---|---|---|
| Frontend | Angular | A structured, opinionated framework that suits a formal business application. SEO is not a priority for an onboarding tool. |
| Backend | .NET with ASP.NET Core Web API | Gives the application robustness, makes it easy to separate responsibilities and to apply an architecture quickly that is clear and ready to scale. It is also flexible about the technologies it integrates with. |
| Database | MySQL | Both permitted databases fit this project. MySQL was chosen mainly because it is lighter to run on Railway. |
| OCR | PaddleOCR | Reads the text from the uploaded images. |
| AI | Google Gemini Flash | Organizes the text read by the OCR into structured data. |
| Deployment | Railway | Hosts the whole application, which makes deployment easier and faster. |

## UI Mockup
[View the mockup and prototype in Figma](https://www.figma.com/design/FEBBjR6PfhmtKvlvfcbxxm)

Screens: initial state, processing, verified result and errors.

## Architecture
[Architecture diagram](docs/MiniKYC_ArchitectureDiagram.drawio): an Angular web application, an ASP.NET Core API, a PaddleOCR service, the Gemini Flash API and a MySQL database. The backend follows Vertical Slice Architecture.

## Main Flow
[Sequence diagram](docs/MiniKYC_SequenceDiagram.drawio): the document is uploaded and validated, PaddleOCR reads the text, Gemini structures it and a stored procedure saves the record.

## Data Model
[Data model diagram](docs/MiniKYC_DataModel.drawio): onboarding requests, their extracted document data and the related email, each with a timestamp.

## Getting Started
   ### Prerequisites
   ### Environment Variables   (table: name, description, example)
   ### Database Setup
   ### Run with Docker
   ### Run Manually
## API Reference
   Endpoints, status codes, link to Swagger
## Testing
   How to run tests, sample synthetic documents
## AI Extraction

Planned design: document data is extracted in three steps, each with a single responsibility.

```mermaid
flowchart LR
    A[ID image] --> B[PaddleOCR<br/>reads the text]
    B -->|text + confidence| C[Gemini Flash<br/>structures the fields]
    C -->|JSON| D[ASP.NET Core<br/>validates and stores]
```

| Step | Responsibility | Example output |
|---|---|---|
| PaddleOCR | Recognizes the text in the image | `MARIA FERNANDEZ TORRES`, `70154892` |
| Gemini Flash | Identifies what each piece of text means | `{"fullName": "...", "documentNumber": "..."}` |
| ASP.NET Core | Checks format and confidence before saving | Accepted or rejected |

**Why both?** OCR returns loose lines of text without knowing which one is the name or the document number. Gemini gives them that meaning, without fixed rules for each document layout.

**Benefits**
- OCR confidence scores help detect unreadable images.
- Only the extracted text is sent to Gemini, not the document image.
- Each stage can be tested and replaced independently.

**Trade-off:** this adds a second service to deploy, and Gemini cannot see the image to correct OCR mistakes.

All prompts used in this project are listed in [PROMPTS.md](PROMPTS.md).
## Technical Decisions and Trade-offs
## Security and Limitations
## Future Improvements