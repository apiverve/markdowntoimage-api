# Markdown to Image API - PHP Package

Markdown to Image converts markdown text into visual image representations, rendering content as PNG, JPEG, or WebP images.

## Installation

Install via Composer:

```bash
composer require apiverve/markdowntoimage
```

## Getting Started

Get your API key at [APIVerve](https://apiverve.com)

### Basic Usage

```php
<?php

require_once 'vendor/autoload.php';

use APIVerve\Markdowntoimage\Client;

// Initialize the client
$client = new Client('YOUR_API_KEY');

// Make a request
$response = $client->execute([
    'markdown' => '# Sample Markdown Document

This is a **sample** markdown document that will be converted to an image.

## Features

- Supports headers
- Supports **bold** and *italic* text
- Supports lists

## Example

This markdown will be rendered as a visual image with customizable dimensions.',
    'width' => 1280,
    'height' => 800,
    'format' => 'png'
]);

// Print the response
print_r($response);
```


### Error Handling

```php
use APIVerve\Markdowntoimage\Client;
use APIVerve\Markdowntoimage\Exceptions\APIException;
use APIVerve\Markdowntoimage\Exceptions\ValidationException;

try {
    $response = $client->execute(['markdown' => '# Sample Markdown Document

This is a **sample** markdown document that will be converted to an image.

## Features

- Supports headers
- Supports **bold** and *italic* text
- Supports lists

## Example

This markdown will be rendered as a visual image with customizable dimensions.', 'width' => 1280, 'height' => 800, 'format' => 'png']);
    print_r($response['data']);
} catch (ValidationException $e) {
    echo "Validation error: " . implode(', ', $e->getErrors());
} catch (APIException $e) {
    echo "API error: " . $e->getMessage();
    echo "Status code: " . $e->getStatusCode();
}
```

### Debug Mode

```php
// Enable debug logging
$client = new Client(
    apiKey: 'YOUR_API_KEY',
    debug: true
);
```

## Example Response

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

## Requirements

- PHP 7.4 or higher
- Guzzle HTTP client

## Documentation

For more information, visit the [API Documentation](https://docs.apiverve.com/ref/markdowntoimage?utm_source=packagist&utm_medium=referral&utm_content=readme).

## Support

- Website: [https://apiverve.com/marketplace/markdowntoimage?utm_source=php&utm_medium=referral&utm_content=readme](https://apiverve.com/marketplace/markdowntoimage?utm_source=php&utm_medium=referral&utm_content=readme)
- Email: hello@apiverve.com

## License

This package is available under the [MIT License](LICENSE).
