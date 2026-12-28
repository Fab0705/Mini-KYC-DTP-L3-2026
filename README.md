# Mini KYC - Digital Onboarding
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![.NET](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Gemini](https://img.shields.io/badge/Gemini_Flash-8E75B2?style=for-the-badge&logo=googlegemini&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Railway](https://img.shields.io/badge/Railway-0B0D0E?style=for-the-badge&logo=railway&logoColor=white)

A full-stack proof of concept that automates identity verification for a digital bank's customer onboarding. Users enter their email and upload an image of their identity document, and an AI/OCR service extracts the key data, which is validated and stored with a timestamp. This replaces the manual document review done by an operator today.

> **Status:** The application runs locally. Public deployment is pending.

## Features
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
An Angular web application, an ASP.NET Core API, a PaddleOCR service, the Gemini Flash API and a MySQL database. The backend follows Vertical Slice Architecture.

[![Architecture diagram](docs/previews/MiniKYC_ArchitectureDiagram.drawio.png)][architecture-viewer]

[Open in the interactive viewer][architecture-viewer] · [Editable source](docs/MiniKYC_ArchitectureDiagram.drawio)

## Main Flow
The document is uploaded and validated, PaddleOCR reads the text, Gemini structures it and a stored procedure saves the record.

[![Sequence diagram](docs/previews/MiniKYC_SequenceDiagram.drawio.png)][sequence-viewer]

[Open in the interactive viewer][sequence-viewer] · [Editable source](docs/MiniKYC_SequenceDiagram.drawio)

## Data Model
Onboarding requests, their extracted document data and the related email, each with a timestamp.

[![Data model diagram](docs/previews/MiniKYC_DataModel.drawio.png)][data-model-viewer]

[Open in the interactive viewer][data-model-viewer] · [Editable source](docs/MiniKYC_DataModel.drawio)

## AI Extraction

Document data is extracted in three steps, each with a single responsibility.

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
| ASP.NET Core | Rejects unreadable or incomplete results before saving | Accepted or rejected |

**Why both?** OCR returns loose lines of text without knowing which one is the name or the document number. Gemini gives them that meaning, without fixed rules for each document layout.

**Benefits**
- OCR confidence scores help detect unreadable images (the API rejects an average below 60%).
- Only the extracted text is sent to Gemini, not the document image.
- Each stage can be tested and replaced independently.

**Trade-off:** this adds a second service to deploy, and Gemini cannot see the image to correct OCR mistakes.

All prompts used in this project are listed in [PROMPTS.md](PROMPTS.md).

## Project Structure

```text
├── backend/MiniKYC.Api/   ASP.NET Core API and its tests
├── frontend/              Angular application
├── ocr-service/           Python service that runs PaddleOCR
├── database/              Table and stored procedure scripts
├── docs/                  Diagrams
└── docker-compose.yml     MySQL and OCR service
```

## Getting Started

The database and the OCR service run in Docker. The API and the frontend run on your machine. Commands are written for Git Bash, macOS or Linux, and start at the repository root unless stated otherwise.

### Prerequisites

| Tool | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10 |
| [Node.js](https://nodejs.org) | 24 |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | Recent, with Compose |
| [Gemini API key](https://aistudio.google.com/apikey) | - |

### 1. Clone and configure

```bash
git clone https://github.com/Fab0705/Mini-KYC-DTP-L3-2026.git
cd Mini-KYC-DTP-L3-2026
cp .env.example .env
```

Edit `.env`. It is ignored by Git, so never commit real values.

| Variable | Description | Example |
|---|---|---|
| `GEMINI_API_KEY` | Your Gemini API key | - |
| `GEMINI_MODEL` | Gemini Flash model to use | `gemini-3.5-flash-lite` |
| `MYSQL_PASSWORD` | Password of the application database user | - |
| `MYSQL_ROOT_PASSWORD` | Password of the MySQL root user | - |
| `ConnectionStrings__Default` | API connection string. Its password must match `MYSQL_PASSWORD` | `Server=localhost;Port=3306;Database=minikyc;User ID=minikyc;Password=...` |
| `OCR_SERVICE_URL` | Address of the OCR service | `http://localhost:8000` |
| `ALLOWED_ORIGINS` | Origins allowed to call the API, separated by commas | `http://localhost:4200` |

### 2. Start the database and the OCR service

```bash
docker compose up -d --build
```

The first run takes several minutes, because it builds the OCR image and downloads its models. Check that both services are `healthy`:

```bash
docker compose ps
```

MySQL creates the tables and the stored procedure from `database/` when its volume is empty.

### 3. Start the API

In a new terminal:

```bash
dotnet run --project backend/MiniKYC.Api/MiniKYC.Api --launch-profile http
```

The API listens on `http://localhost:5051`, and Swagger UI is at <http://localhost:5051/swagger>.

### 4. Start the frontend

In another terminal:

```bash
cd frontend
npm ci
npm start
```

Open <http://localhost:4200>, enter an email, upload an image and select **Process document**. Use made-up documents only, never a real ID.

The API address is set in `frontend/src/environments/`: `environment.development.ts` for local work and `environment.ts` for production builds.

### Stop and reset

Press `Ctrl+C` in the API and frontend terminals, then stop the containers:

```bash
docker compose down
```

To also delete the stored data and the downloaded models, and run the database scripts again:

```bash
docker compose down -v
```

See the saved records (it asks for `MYSQL_PASSWORD`):

```bash
docker compose exec db mysql -uminikyc -p minikyc -e "SELECT * FROM extracted_documents;"
```

### Troubleshooting

| Problem | What to do |
|---|---|
| Docker stops responding when the OCR service starts | Give Docker more memory (6 GB is a safe value) |
| The browser blocks the request (CORS) | Add the frontend address to `ALLOWED_ORIGINS` and restart the API |
| `502` saying the AI service failed | Gemini may be overloaded. Retry, or set a lighter `GEMINI_MODEL` and restart the API |
| `503` when saving | Check that the database is `healthy` and that both passwords match |
| Changes in `database/` are not applied | Run `docker compose down -v`, which deletes the data, then start again |
| View the OCR service logs | `docker compose logs ocr --tail 50` |

## API Reference

### `POST /api/onboardings`

Body: `multipart/form-data`

| Field | Description |
|---|---|
| `email` | Customer email |
| `document` | JPG or PNG image, 5 MB maximum |

```bash
curl -X POST http://localhost:5051/api/onboardings -F "email=ana@example.com" -F "document=@test-id.png"
```

Response `201 Created`:

```json
{
  "requestId": 1,
  "email": "ana@example.com",
  "fullName": "MARIA FERNANDEZ TORRES",
  "documentNumber": "70154892",
  "documentType": "DNI",
  "createdAt": "2026-12-28T10:00:00Z"
}
```

Errors use the `ProblemDetails` format:

| Status | Meaning |
|---|---|
| 400 | Missing or invalid email or file |
| 413 | File larger than 5 MB |
| 415 | File is not a JPG or PNG image |
| 422 | The document could not be read |
| 502 | The OCR or AI service failed |
| 503 | The database is unavailable |
| 504 | The OCR or AI service took too long |

## Testing

Backend unit and integration tests. They use fake OCR, AI and database services, so they need neither Docker nor an API key:

```bash
dotnet test backend/MiniKYC.Api/MiniKYC.Api.slnx
```

Frontend tests:

```bash
cd frontend
npm test -- --watch=false
```

For a manual end-to-end test, create a synthetic ID image with an invented name and number, clearly marked as a specimen.

## Technical Decisions and Trade-offs

| Decision | Benefit | Cost |
|---|---|---|
| Vertical Slice Architecture | Everything for one use case lives together | Some patterns may repeat as features grow |
| Dapper with a stored procedure | The three inserts run in one transaction, with little code | SQL is versioned and tested separately |
| Separate OCR service | PaddleOCR runs in Python without affecting the API | One more service to run and deploy |
| Lightweight PaddleOCR models | Lower memory use | May be less accurate than the larger models |

## Security and Limitations

- Secrets come from environment variables.
- The API checks the file's content, not only its name, and does not store the image.
- The text read from the document is sent to Google's Gemini API.
- There is no authentication or rate limiting: this is a proof of concept, not for real identity data.
- A Gemini overload is not retried automatically.
- The stored procedure is not covered by automated tests.

## Future Improvements

- Let the user review and correct the extracted data before saving.
- Retry temporary Gemini failures.
- Add authentication and rate limiting.
- Deploy to Railway and publish the public URL here.

[architecture-viewer]: https://viewer.diagrams.net/?tags=%7B%7D&lightbox=1&viewer-ui=modern&highlight=0000ff&edit=_blank&layers=1&nav=1&title=MiniKYC_ArchitectureDiagram.drawio&dark=auto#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#%7B%22pageId%22%3A%22EoWiMbtcoG1tWhVCWwal%22%7D
[sequence-viewer]: https://viewer.diagrams.net/?tags=%7B%7D&lightbox=1&viewer-ui=modern&highlight=0000ff&edit=_blank&layers=1&nav=1&title=MiniKYC_SequenceDiagram.drawio&dark=auto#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#%7B%22pageId%22%3A%22b5b7bab2-c9e2-2cf4-8b2a-24fd1a2a6d21%22%7D
[data-model-viewer]: https://viewer.diagrams.net/?tags=%7B%7D&lightbox=1&viewer-ui=modern&highlight=0000ff&edit=_blank&layers=1&nav=1&title=MiniKYC_DataModel.drawio&dark=auto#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#%7B%22pageId%22%3A%22ALGKRwEg3kSM39ri37So%22%7D
