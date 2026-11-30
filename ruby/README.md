# Markdown to Image API - Ruby Gem

Markdown to Image converts markdown text into visual image representations, rendering content as PNG, JPEG, or WebP images.

## Installation

Add this line to your application's Gemfile:

```ruby
gem 'apiverve_markdowntoimage'
```

And then execute:

```bash
$ bundle install
```

Or install it yourself as:

```bash
$ gem install apiverve_markdowntoimage
```

## Getting Started

Get your API key at [APIVerve](https://apiverve.com)

### Basic Usage

```ruby
require 'apiverve_markdowntoimage'

# Initialize the client
client = APIVerve::Markdowntoimage::Client.new(api_key: "YOUR_API_KEY")

# Make a request
response = client.execute({
  markdown: "# Sample Markdown Document

This is a **sample** markdown document that will be converted to an image.

## Features

- Supports headers
- Supports **bold** and *italic* text
- Supports lists

## Example

This markdown will be rendered as a visual image with customizable dimensions.",
  width: 1280,
  height: 800,
  format: "png"
})

# Print the response
puts response
```


### Error Handling

```ruby
begin
  response = client.execute({ markdown: "# Sample Markdown Document

This is a **sample** markdown document that will be converted to an image.

## Features

- Supports headers
- Supports **bold** and *italic* text
- Supports lists

## Example

This markdown will be rendered as a visual image with customizable dimensions.", width: 1280, height: 800, format: "png" })
  puts response["data"]
rescue APIVerve::Markdowntoimage::ValidationError => e
  puts "Validation error: #{e.errors.join(', ')}"
rescue APIVerve::Markdowntoimage::APIError => e
  puts "API error: #{e.message}"
  puts "Status code: #{e.status_code}"
end
```

### Debug Mode

```ruby
# Enable debug logging
client = APIVerve::Markdowntoimage::Client.new(
  api_key: "YOUR_API_KEY",
  debug: true
)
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

## Documentation

For more information, visit the [API Documentation](https://docs.apiverve.com/ref/markdowntoimage?utm_source=rubygems&utm_medium=referral&utm_content=readme).

## Support

- Website: [https://apiverve.com/marketplace/markdowntoimage?utm_source=ruby&utm_medium=referral&utm_content=readme](https://apiverve.com/marketplace/markdowntoimage?utm_source=ruby&utm_medium=referral&utm_content=readme)
- Email: hello@apiverve.com

## License

This gem is available under the [MIT License](LICENSE).
