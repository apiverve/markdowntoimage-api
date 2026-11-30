# Markdown to Image API

Markdown to Image converts markdown text into visual image representations, rendering content as PNG, JPEG, or WebP images.

[![npm version](https://img.shields.io/npm/v/@apiverve/markdowntoimage.svg)](https://www.npmjs.com/package/@apiverve/markdowntoimage)

This is a JavaScript wrapper for the [Markdown to Image API](https://apiverve.com/marketplace/markdowntoimage?utm_source=npm&utm_medium=referral&utm_content=readme)

---

## Installation

Using npm:
```shell
npm install @apiverve/markdowntoimage
```

Using yarn:
```shell
yarn add @apiverve/markdowntoimage
```

---

## Configuration

Before using the Markdown to Image API client, you have to setup your account and obtain your API Key.
You can get it by signing up at [https://apiverve.com](https://apiverve.com?utm_source=npm&utm_medium=referral&utm_content=readme)

---

## Quick Start

[Get started with the Quick Start Guide](https://docs.apiverve.com/quickstart?utm_source=npm&utm_medium=referral&utm_content=readme)

The Markdown to Image API documentation is found here: [https://docs.apiverve.com/ref/markdowntoimage](https://docs.apiverve.com/ref/markdowntoimage?utm_source=npm&utm_medium=referral&utm_content=readme).
You can find parameters, example responses, and status codes documented here.

### Setup

```javascript
const markdowntoimageAPI = require('@apiverve/markdowntoimage');
const api = new markdowntoimageAPI({
    api_key: '[YOUR_API_KEY]'
});
```

---

## Usage

---

### Perform Request

Using the API is simple. All you have to do is make a request. The API will return a response with the data you requested.

```javascript
var query = {
  "markdown": "# Sample Markdown Document\n\nThis is a **sample** markdown document that will be converted to an image.\n\n## Features\n\n- Supports headers\n- Supports **bold** and *italic* text\n- Supports lists\n\n## Example\n\nThis markdown will be rendered as a visual image with customizable dimensions.",
  "width": 1280,
  "height": 800,
  "format": "png"
};

api.execute(query, function (error, data) {
    if (error) {
        return console.error(error);
    } else {
        console.log(data);
    }
});
```

---

### Using Promises

You can also use promises to make requests. The API returns a promise that you can use to handle the response.

```javascript
var query = {
  "markdown": "# Sample Markdown Document\n\nThis is a **sample** markdown document that will be converted to an image.\n\n## Features\n\n- Supports headers\n- Supports **bold** and *italic* text\n- Supports lists\n\n## Example\n\nThis markdown will be rendered as a visual image with customizable dimensions.",
  "width": 1280,
  "height": 800,
  "format": "png"
};

api.execute(query)
    .then(data => {
        console.log(data);
    })
    .catch(error => {
        console.error(error);
    });
```

---

### Using Async/Await

You can also use async/await to make requests. The API returns a promise that you can use to handle the response.

```javascript
async function makeRequest() {
    var query = {
  "markdown": "# Sample Markdown Document\n\nThis is a **sample** markdown document that will be converted to an image.\n\n## Features\n\n- Supports headers\n- Supports **bold** and *italic* text\n- Supports lists\n\n## Example\n\nThis markdown will be rendered as a visual image with customizable dimensions.",
  "width": 1280,
  "height": 800,
  "format": "png"
};

    try {
        const data = await api.execute(query);
        console.log(data);
    } catch (error) {
        console.error(error);
    }
}
```

---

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

---

## Customer Support

Need any assistance? [Get in touch with Customer Support](https://apiverve.com/contact?utm_source=npm&utm_medium=referral&utm_content=readme).

---

## Updates

Stay up to date by following [@apiverveHQ](https://twitter.com/apiverveHQ) on Twitter.

---

## Legal

All usage of the APIVerve website, API, and services is subject to the [APIVerve Terms of Service](https://apiverve.com/terms?utm_source=npm&utm_medium=referral&utm_content=readme) and [Privacy Policy](https://apiverve.com/privacy?utm_source=npm&utm_medium=referral&utm_content=readme).

---

## License
Licensed under the MIT License (MIT)

Copyright (&copy;) 2026 APIVerve, and EvlarSoft LLC

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
