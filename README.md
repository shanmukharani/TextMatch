# TextMatch – Text Similarity Checker API

A small ASP.NET Core (.NET 10) Web API that compares two texts and returns a
**Jaccard similarity** percentage with a Low / Moderate / High classification.
No database: everything is computed on the submitted text.

## How it works

1. **Preprocess** – lowercase, remove apostrophes, replace other punctuation with spaces, collapse whitespace.
2. **Tokenize** – split into words.
3. **Sets** – A and B are the *unique* words of each text.
4. **Jaccard** – `J(A,B) = |A ∩ B| / |A ∪ B| × 100`

Example: `I love learning programming` vs `I enjoy learning programming`
- A = {i, love, learning, programming}, B = {i, enjoy, learning, programming}
- Common = 3, Union = 5 → **60%** → Moderate

### Classification (configurable in `appsettings.json`)

| Score | Level |
|---|---|
| < 30% | Low |
| 30% – < 70% | Moderate |
| ≥ 70% | High |

## Run

```bash
dotnet run
# listens on http://localhost:5080
```

In GitHub Codespaces, open the forwarded port 5080 (set visibility as needed).

## Endpoint

`POST /api/similarity/compare`

```json
{ "text1": "I love learning programming", "text2": "I enjoy learning programming" }
```

Response (200):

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

Validation errors (400, `application/problem+json`): missing/empty/whitespace-only text,
text over 10,000 characters, or text with no letters/digits (e.g. `"!!!"`).

## Testing

- `TextMatch.http` (VS Code REST Client) or import `postman/TextMatch.postman_collection.json` into Postman.

## Limitations

Jaccard measures **word overlap**, not meaning. Sentences with the same meaning but
different words score low. This is a text similarity checker, not an AI plagiarism detector.
Also: word order is ignored, and no stemming/stop-word removal is applied.
