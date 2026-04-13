# 🌍 Translation Service API (.NET 10 + Azure Translator)

A **production-ready, scalable Translation Web API** built using **.NET 10** and **Azure Cognitive Services (Translator)**.
This service supports translating multiple document formats while preserving structure as much as possible.

---

# 🚀 Features

## 🔹 Core Capabilities

* Translate **single document (≤ 50MB)**
* Supports:

  * ✅ HTML (structure-aware)
  * ✅ Markdown (.md)
  * ✅ Plain Text (.txt)
  * ✅ Word (.docx)
  * ✅ PDF (text extraction mode via PdfPig and IText)
* **Auto language detection** (optional override)
* Returns translated file in **same format**

---

## 🔹 Enterprise Features

* 🔐 JWT Authentication
* ⚡ Fixed Window Rate Limiting
* 🔄 Retry support (Polly-ready)
* 📦 Clean Architecture (extensible)
* 🧠 Chunk-based translation (prevents API limits)
* 🚀 Async-ready design (future scalability)

---

# 🏗️ Project Structure

```plaintext
TranslationService.sln

├── Translation.API
│   ├── Controllers
│   │   └── TranslationController.cs
│   ├── Program.cs
│   └── appsettings.json

├── Translation.Application
│   ├── Interfaces
│   │   ├── ITranslationService.cs
│   │   ├── ITranslationProvider.cs
│   │   └── IDocumentProcessor.cs
│   ├── Services
│   │   └── TranslationService.cs

├── Translation.Infrastructure
│   ├── Azure
│   │   └── AzureTranslatorProvider.cs
│   ├── DocumentProcessors
│   │   ├── TextProcessor.cs
│   │   ├── HtmlProcessor.cs
│   │   ├── MarkdownProcessor.cs
│   │   ├── WordProcessor.cs
│   │   └── PdfProcessor.cs
```

---

# ⚙️ Setup & Installation

## 1️⃣ Clone Repository

```bash
git clone <your-repo-url>
cd TranslationService
```

---

## 2️⃣ Install Dependencies

```bash
dotnet restore
```

---

## 3️⃣ Configure Azure Translator

Update `appsettings.json`:

```json
{
  "AzureTranslator": {
    "Endpoint": "https://api.cognitive.microsofttranslator.com/",
    "Key": "YOUR_AZURE_KEY"
  }
}
```

---

## 4️⃣ Run Application

```bash
dotnet run --project Translation.API
```

Swagger UI:

```
https://localhost:<port>/swagger
```

---

# 🔐 Authentication

This API uses **JWT Bearer Token**.

### Example Header:

```
Authorization: Bearer <your-token>
```

> Note: JWT validation is configured in `Program.cs`

---

# 📡 API Endpoint

## 🔹 Translate File

```http
POST /api/translation/translate
```

### Request (multipart/form-data)

| Field          | Type   | Required |
| -------------- | ------ | -------- |
| file           | File   | ✅        |
| targetLanguage | string | ✅        |
| sourceLanguage | string | ❌        |

---

### Example cURL

```bash
curl -X POST "https://localhost:5001/api/translation/translate?targetLanguage=fr" \
  -H "Authorization: Bearer <token>" \
  -F "file=@sample.html"
```

---

### Response

* Returns translated file
* Same content type as input
* File name prefixed with `translated_`

---

# 🧠 How It Works

```text
Upload File
   ↓
Detect Processor (HTML, Markdown, etc.)
   ↓
Extract Content
   ↓
Translate (Azure Translator - SINGLE CALL)
   ↓
Rebuild File
   ↓
Return Response
```

---

# 📄 Supported Formats

| Format   | Support Level | Notes                |
| -------- | ------------- | -------------------- |
| HTML     | ✅ High        | Structure preserved  |
| Markdown | ⚠️ Medium     | Depends on content   |
| TXT      | ✅ High        | Fully supported      |
| DOCX     | ✅ High        | Structure-aware      |
| PDF      | ⚠️ Limited    | Text extraction only |

---

# ⚠️ Limitations

* PDF layout preservation is limited (PdfPig and IText constraint)
* Markdown complex plugins may not fully preserve structure
* HTML `<script>` and `<style>` are not translated
* Large documents may require async processing (future enhancement)

---

# 🛠️ Future Enhancements

* 🔥 Azure Blob Storage integration
* 🔥 Background job processing (Service Bus / Queue)
* 🔥 LLM-based translation provider
* 🔥 Advanced DOCX formatting (tables, headers, styles)
* 🔥 Translation caching (cost optimization)
* 🔥 Parallel batch translation (performance boost)

---

# 🧪 Error Handling

Common validations:

* ❌ Empty file
* ❌ File size > 50MB
* ❌ Unsupported file type
* ❌ Invalid language code

---

# 📈 Performance Considerations

* Uses **chunking** to avoid API limits
* Stream-based processing (memory safe)
* Ready for horizontal scaling
* Rate limiting protects API abuse

---

# 🤝 Contribution

1. Fork repository
2. Create feature branch
3. Commit changes
4. Create pull request

---

# 👨‍💻 Author

Asim Kumar (Azure AI Enthusiast).

---

# ⭐ Final Notes

This project is designed to be:

* **Extensible**
* **Scalable**
* **Production-ready**

Use it as a foundation for:

* AI-powered document processing
* Enterprise localization pipelines
* Azure AI integrations

---
