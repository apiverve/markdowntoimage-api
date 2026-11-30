# Markdown to Image API - Dart/Flutter Client

Markdown to Image converts markdown text into visual image representations, rendering content as PNG, JPEG, or WebP images.

[![pub package](https://img.shields.io/pub/v/apiverve_markdowntoimage.svg)](https://pub.dev/packages/apiverve_markdowntoimage)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

This is the Dart/Flutter client for the [Markdown to Image API](https://apiverve.com/marketplace/markdowntoimage?utm_source=dart&utm_medium=referral&utm_content=readme).

## Installation

Add this to your `pubspec.yaml`:

```yaml
dependencies:
  apiverve_markdowntoimage: ^1.2.7
```

Then run:

```bash
dart pub get
# or for Flutter
flutter pub get
```

## Usage

```dart
import 'package:apiverve_markdowntoimage/apiverve_markdowntoimage.dart';

void main() async {
  final client = MarkdowntoimageClient('YOUR_API_KEY');

  try {
    final response = await client.execute({
      'markdown': '# Sample Markdown Document

This is a **sample** markdown document that will be converted to an image.

## Features

- Supports headers
- Supports **bold** and *italic* text
- Supports lists

## Example

This markdown will be rendered as a visual image with customizable dimensions.',
      'width': 1280,
      'height': 800,
      'format': 'png'
    });

    print('Status: ${response.status}');
    print('Data: ${response.data}');
  } catch (e) {
    print('Error: $e');
  }
}
```

## Response

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "width": 1280,
    "height": 800,
    "format": "png",
    "imageName": "58a62029-fae9-4fe6-ac7b-28b3e043d2e9.png",
    "expires": 1796160531192,
    "downloadURL": "https://storage.googleapis.com/apiverve/APIData/markdowntoimage/58a62029-fae9-4fe6-ac7b-28b3e043d2e9.png?GoogleAccessId=635500398038-compute%40developer.gserviceaccount.com&Expires=1796160531&Signature=Sdre%2BI6m5ZJUKy68HkJY51v4dns0SmOlcddwkd74AM6h8%2FpfRqUCCsYHks%2FxpJm5YAM1aCI6FGt2WeF3bPTdWkwGCyHQeadyRx1HhzU7w1gNJq8Ipe%2Fzou3VJfSBwikfsNFCivuqlFo9R42gnFbsALzWJ9fAgJtRW7O9K4E9akY%2FGqzSNGyRWILH%2FVjO2ksx4tN3nenrT%2FVvHh39VXi4zNBbuHAAb%2FERVQxrqooquBJxm9PE3thEIb4ALpunjDHFNGvyv1jc0mDD0jktF0%2FhfrmP0Dsev7Pxc4bMfCVGcNj4Ur5NDcXxgCcSnMv15RTvZkzsEYHx830nbdbgpbUkkA%3D%3D",
    "markdownLength": 282,
    "htmlLength": 376
  }
}
```

## API Reference

- **API Home:** [Markdown to Image API](https://apiverve.com/marketplace/markdowntoimage?utm_source=dart&utm_medium=referral&utm_content=readme)
- **Documentation:** [docs.apiverve.com/ref/markdowntoimage](https://docs.apiverve.com/ref/markdowntoimage?utm_source=dart&utm_medium=referral&utm_content=readme)

## Authentication

All requests require an API key. Get yours at [apiverve.com](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme).

## License

MIT License - see [LICENSE](LICENSE) for details.

---

Built with Dart for [APIVerve](https://apiverve.com?utm_source=dart&utm_medium=referral&utm_content=readme)
