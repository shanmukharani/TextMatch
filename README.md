
# TextMatch – Text Similarity Checker API

A lightweight REST API built using C# and ASP.NET Core (.NET 10) that compares two text inputs using the Jaccard Similarity algorithm. It returns a similarity percentage, common words, and a classification of Low, Moderate, or High.

## How It Works

1. **Preprocess** – Converts text to lowercase, removes apostrophes, replaces other punctuation with spaces, and collapses whitespace.
2. **Tokenize** – Splits the processed text into individual words.
3. **Create Sets** – Converts words into unique word sets (A and B).
4. **Calculate Similarity** – Uses Jaccard Similarity to measure word overlap.

**Formula:**

J(A, B) = |A ∩ B| / |A ∪ B| × 100

### Example

Text 1: `I love learning programming`

Text 2: `I enjoy learning programming`

- A = {i, love, learning, programming}
- B = {i, enjoy, learning, programming}
- Common words = 3
- Total unique words = 5

**Similarity = (3 / 5) × 100 = 60% (Moderate)**

### Classification

The similarity thresholds are configurable in `appsettings.json`.

| Similarity Score | Classification |
|---|---|
| Below 30% | Low |
| 30% to below 70% | Moderate |
| 70% and above | High |

## Tech Stack

- C#
- ASP.NET Core Web API (.NET 10)
- Jaccard Similarity Algorithm
- Postman / curl
- Git and GitHub

## Project Structure

```text
TextMatch/
├── Controllers/
│   └── SimilarityController.cs       # Handles API requests and responses
├── Models/
│   └── TextComparisonRequest.cs      # Defines the input text structure
├── DTOs/
│   └── SimilarityResponse.cs         # Defines the API response structure
├── Services/
│   ├── ISimilarityService.cs         # Defines the similarity service contract
│   └── SimilarityService.cs          # Implements the Jaccard similarity logic
├── Utilities/
│   └── TextPreprocessor.cs           # Cleans and tokenizes input text
├── postman/
│   └── TextMatch.postman_collection.json  # Contains API test requests
├── Program.cs                        # Configures and starts the application
├── appsettings.json                  # Stores application configuration
├── TextMatch.csproj                  # Defines project settings and dependencies
└── README.md                         # Documents the project
```

## API Endpoint

**Method:** `POST`

**Endpoint:** `/api/similarity/compare`

### Request Body

```json
{
  "text1": "I love learning programming",
  "text2": "I enjoy learning programming"
}
```

### Sample Response (200 OK)

```json
{
  "text1": "I love learning programming",
  "text2": "I enjoy learning programming",
  "similarityPercentage": 60,
  "classification": "Moderate",
  "algorithm": "Jaccard",
  "text1Words": ["i", "learning", "love", "programming"],
  "text2Words": ["enjoy", "i", "learning", "programming"],
  "commonWords": ["i", "learning", "programming"],
  "commonWordCount": 3,
  "totalUniqueWordCount": 5
}
```

### Input Validation

The API returns HTTP 400 Bad Request with `application/problem+json` error details for:

- Missing, empty, or whitespace-only text.
- Text exceeding 10,000 characters.
- Text containing no letters or digits (e.g., `"!!!"`).

## Run Locally

### Prerequisites

- .NET 10 SDK
- Visual Studio Code

### Steps

1. Clone the repository:

   ```bash
   git clone https://github.com/shanmukharani/TextMatch.git
   ```

2. Navigate to the project directory:

   ```bash
   cd TextMatch
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Build the project:

   ```bash
   dotnet build
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

The API will start at the local URL displayed in the terminal.

### Test the API

Use Postman or curl to send a POST request to `/api/similarity/compare`.

Example using curl:

```bash
curl -X POST http://localhost:5000/api/similarity/compare \
-H "Content-Type: application/json" \
-d '{"text1":"I love learning programming","text2":"I enjoy learning programming"}'
```

Replace port `5000` with the port displayed in your terminal.

## Testing

The API was tested with the following scenarios:

- Identical text inputs.
- Partial similarity between texts.
- Texts with no common words.
- Case-insensitive comparison.
- Punctuation handling.
- Empty input validation.
- Whitespace-only input validation.

## Limitations

- Jaccard measures word overlap, not semantic meaning.
- Sentences with the same meaning but different words may receive low similarity scores.
- Word order is ignored.
- No stemming or stop-word removal is applied.
- This is a text similarity checker, not an AI plagiarism detector.
