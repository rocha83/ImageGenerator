# Rochas.ImageGenerator

[English](#english) | [Português](#português) | [Español](#español) | [Deutsch](#deutsch) | [Français](#français)

---

## English

Rochas.ImageGenerator is a simple .NET library that generates base64-encoded images and QR codes. It is built on top of SixLabors.ImageSharp, QRCoder-ImageSharp and OpenGraph-Net, and targets netstandard2.1, so it can be used in .NET Core 3.0+, .NET 5+ and newer .NET runtimes.

### What the library does

The library provides three main classes:

- **ImageRender** - The core class. It converts images between binary content, streams, base64 strings, URLs and files, and can resize images to a maximum width.
- **ImageFilter** - Applies visual effects to an image, such as opacity adjustment, blur, watermark and single filters.
- **QRCodeRender** - Generates QR codes from any text content and saves them as base64 or binary files.

All classes implement `IDisposable` and should be used with the `using` statement.

### ImageRender

Located in the `Rochas.ImageGenerator` namespace. The constructor receives an `ImageFormatEnum` value that defines the encoding format (Jpg, Png, Bmp, Gif or WebP).

Base64 methods:

- `GetImageBase64Content(byte[] imageBytes, int maxWidth = 0)`
- `GetImageBase64Content(Stream imageStream, int maxWidth = 0)`
- `GetImageBase64Content(Image imageBitmap)`
- `GetImageOnUrlBase64Content(string imageUrl, int maxWidth = 0)` (async)
- `GetImageOnUrlBase64ContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageOnFileSystemBase64Content(string filePath, int maxWidth = 0)`
- `GetImageOnSiteHeaderBase64Content(string siteUrl, int maxWidth = 0)` (async, reads the OpenGraph header image)

Binary methods:

- `GetImageBinaryContent(string base64Image, int maxWidth = 0)`
- `GetImageBinaryContent(Image imageBitmap)`
- `GetImageUrlBinaryContent(string imageUrl, int maxWidth = 0)` (async)
- `GetImageUrlBinaryContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageFileBinaryContent(string filePath, int maxWidth = 0)`

File methods:

- `SaveBase64ImageFile(string filePath, string base64Image)`
- `SaveBinaryImageFile(string filePath, byte[] imageBytes)` (writes the base64 text to the file)

### ImageFilter

Located in the `Rochas.ImageGenerator.Filters` namespace. It can be instantiated with `new ImageFilter()` or with the `ImageFilter(ImageFormatEnum)` constructor to define the output format.

- `AjustOpacity(byte[] imageContent, int opacityPercent)` - Adjusts the opacity (0 to 100).
- `BlurImage(byte[] imageContent, int horizontalPosition, int verticalPosition, int width, int height, ImageFilterLevelEnum level)` - Applies a gaussian blur to a rectangular region.
- `BlurImage(byte[] imageContent, double horizontalPercent, double verticalPercent, ImageFilterLevelEnum level)` - Blurs a region defined by percentages.
- `RenderWaterMarkedImage(byte[] imageContent, byte[] waterMarkContent, double percPosX, double percPosY)` - Draws a watermark over the image.
- `RenderWaterMarkedImage(string base64ImageContent, string base64WaterMarkContent, int percPosX, int percPosY)` - Same as above, working with base64 strings.
- `ApplySingleFilter(byte[] imageContent, ImageFilterTypeEnum filterType, ImageFilterLevelEnum? level = null)` - Applies a single filter.

`ImageFilterTypeEnum` values: `Grayscale`, `Sefia`, `ColorInvert`, `Lightness`, `OilPaint`, `AutoFilter`.
`ImageFilterLevelEnum` values: `Light`, `Medium`, `Hard`.

### QRCodeRender

Located in the `Rochas.ImageGenerator` namespace. It renders a QR code in PNG format and returns it as a base64 string.

- `GetQRCodeBase64Content(string textContent, int pixels = 5)` - Returns the base64 content of the QR code.
- `GetQRCodeBinaryContent(string textContent, int size = 5)` - Returns the base64 content of the QR code.
- `SaveQRCodeBase64File(string filePath, string base64Content)` - Saves the QR code as a binary image file.
- `SaveQRCodeBinaryFile(string filePath, byte[] binaryContent)` - Saves the QR code as a base64 text file.

### Quick start

```csharp
using System;
using System.IO;
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;

// 1. Create an ImageRender for PNG format
using var render = new ImageRender(ImageFormatEnum.Png);

// Convert an image file to base64, resizing it to a maximum width of 800px
string base64Image = render.GetImageBase64Content(File.ReadAllBytes("photo.jpg"), maxWidth: 800);

// Save the generated content as a PNG file
render.SaveBase64ImageFile("photo.png", base64Image);

// 2. Apply a grayscale filter using ImageFilter
using var filter = new ImageFilter(ImageFormatEnum.Png);

byte[] filteredBytes = filter.ApplySingleFilter(
    Convert.FromBase64String(base64Image),
    ImageFilterTypeEnum.Grayscale,
    ImageFilterLevelEnum.Hard);

string filteredBase64 = render.GetImageBase64Content(filteredBytes);

// 3. Generate a QR code
using var qr = new QRCodeRender();

string qrBase64 = qr.GetQRCodeBase64Content("https://github.com/rocha83/ImageGenerator");
qr.SaveQRCodeBase64File("qrcode.png", qrBase64);
```

### Installation

Add the package to your project with the .NET CLI:

```bash
dotnet add package Rochas.ImageGenerator
```

Or install it through the NuGet Package Manager in Visual Studio.

### Requirements

- .NET Standard 2.1 compatible runtime (.NET Core 3.0+, .NET 5+ or later)

### License

This project is distributed under the GNU General Public License v2. See the LICENSE file for more details.

---

## Português

O Rochas.ImageGenerator é uma biblioteca .NET simples que gera imagens codificadas em base64 e códigos QR. Ela é construída sobre SixLabors.ImageSharp, QRCoder-ImageSharp e OpenGraph-Net, e tem como alvo o netstandard2.1, podendo ser usada em .NET Core 3.0+, .NET 5+ e runtimes .NET mais recentes.

### O que a biblioteca faz

A biblioteca fornece três classes principais:

- **ImageRender** - A classe principal. Converte imagens entre conteúdo binário, streams, strings base64, URLs e arquivos, além de redimensionar imagens para uma largura máxima.
- **ImageFilter** - Aplica efeitos visuais a uma imagem, como ajuste de opacidade, desfoque, marca d'água e filtros únicos.
- **QRCodeRender** - Gera códigos QR a partir de qualquer conteúdo de texto e os salva como arquivos base64 ou binários.

Todas as classes implementam `IDisposable` e devem ser usadas com a instrução `using`.

### ImageRender

Está no namespace `Rochas.ImageGenerator`. O construtor recebe um valor `ImageFormatEnum` que define o formato de codificação (Jpg, Png, Bmp, Gif ou WebP).

Métodos base64:

- `GetImageBase64Content(byte[] imageBytes, int maxWidth = 0)`
- `GetImageBase64Content(Stream imageStream, int maxWidth = 0)`
- `GetImageBase64Content(Image imageBitmap)`
- `GetImageOnUrlBase64Content(string imageUrl, int maxWidth = 0)` (assíncrono)
- `GetImageOnUrlBase64ContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageOnFileSystemBase64Content(string filePath, int maxWidth = 0)`
- `GetImageOnSiteHeaderBase64Content(string siteUrl, int maxWidth = 0)` (assíncrono, lê a imagem de cabeçalho do OpenGraph)

Métodos binários:

- `GetImageBinaryContent(string base64Image, int maxWidth = 0)`
- `GetImageBinaryContent(Image imageBitmap)`
- `GetImageUrlBinaryContent(string imageUrl, int maxWidth = 0)` (assíncrono)
- `GetImageUrlBinaryContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageFileBinaryContent(string filePath, int maxWidth = 0)`

Métodos de arquivo:

- `SaveBase64ImageFile(string filePath, string base64Image)`
- `SaveBinaryImageFile(string filePath, byte[] imageBytes)` (grava o texto base64 no arquivo)

### ImageFilter

Está no namespace `Rochas.ImageGenerator.Filters`. Pode ser instanciado com `new ImageFilter()` ou com o construtor `ImageFilter(ImageFormatEnum)` para definir o formato de saída.

- `AjustOpacity(byte[] imageContent, int opacityPercent)` - Ajusta a opacidade (0 a 100).
- `BlurImage(byte[] imageContent, int horizontalPosition, int verticalPosition, int width, int height, ImageFilterLevelEnum level)` - Aplica um desfoque gaussiano a uma região retangular.
- `BlurImage(byte[] imageContent, double horizontalPercent, double verticalPercent, ImageFilterLevelEnum level)` - Desfoca uma região definida por porcentagens.
- `RenderWaterMarkedImage(byte[] imageContent, byte[] waterMarkContent, double percPosX, double percPosY)` - Desenha uma marca d'água sobre a imagem.
- `RenderWaterMarkedImage(string base64ImageContent, string base64WaterMarkContent, int percPosX, int percPosY)` - O mesmo acima, trabalhando com strings base64.
- `ApplySingleFilter(byte[] imageContent, ImageFilterTypeEnum filterType, ImageFilterLevelEnum? level = null)` - Aplica um único filtro.

Valores de `ImageFilterTypeEnum`: `Grayscale`, `Sefia`, `ColorInvert`, `Lightness`, `OilPaint`, `AutoFilter`.
Valores de `ImageFilterLevelEnum`: `Light`, `Medium`, `Hard`.

### QRCodeRender

Está no namespace `Rochas.ImageGenerator`. Ele renderiza um código QR no formato PNG e o retorna como uma string base64.

- `GetQRCodeBase64Content(string textContent, int pixels = 5)` - Retorna o conteúdo base64 do código QR.
- `GetQRCodeBinaryContent(string textContent, int size = 5)` - Retorna o conteúdo base64 do código QR.
- `SaveQRCodeBase64File(string filePath, string base64Content)` - Salva o código QR como um arquivo de imagem binária.
- `SaveQRCodeBinaryFile(string filePath, byte[] binaryContent)` - Salva o código QR como um arquivo de texto base64.

### Início rápido

```csharp
using System;
using System.IO;
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;

// 1. Create an ImageRender for PNG format
using var render = new ImageRender(ImageFormatEnum.Png);

// Convert an image file to base64, resizing it to a maximum width of 800px
string base64Image = render.GetImageBase64Content(File.ReadAllBytes("photo.jpg"), maxWidth: 800);

// Save the generated content as a PNG file
render.SaveBase64ImageFile("photo.png", base64Image);

// 2. Apply a grayscale filter using ImageFilter
using var filter = new ImageFilter(ImageFormatEnum.Png);

byte[] filteredBytes = filter.ApplySingleFilter(
    Convert.FromBase64String(base64Image),
    ImageFilterTypeEnum.Grayscale,
    ImageFilterLevelEnum.Hard);

string filteredBase64 = render.GetImageBase64Content(filteredBytes);

// 3. Generate a QR code
using var qr = new QRCodeRender();

string qrBase64 = qr.GetQRCodeBase64Content("https://github.com/rocha83/ImageGenerator");
qr.SaveQRCodeBase64File("qrcode.png", qrBase64);
```

### Instalação

Adicione o pacote ao seu projeto com a CLI do .NET:

```bash
dotnet add package Rochas.ImageGenerator
```

Ou instale-o pelo Gerenciador de Pacotes NuGet no Visual Studio.

### Requisitos

- Runtime compatível com .NET Standard 2.1 (.NET Core 3.0+, .NET 5+ ou superior)

### Licença

Este projeto é distribuído sob a Licença Pública Geral GNU v2. Consulte o arquivo LICENSE para mais detalhes.

---

## Español

Rochas.ImageGenerator es una biblioteca .NET sencilla que genera imágenes codificadas en base64 y códigos QR. Está construida sobre SixLabors.ImageSharp, QRCoder-ImageSharp y OpenGraph-Net, y apunta a netstandard2.1, por lo que se puede usar en .NET Core 3.0+, .NET 5+ y en versiones más recientes de .NET.

### Qué hace la biblioteca

La biblioteca proporciona tres clases principales:

- **ImageRender** - La clase principal. Convierte imágenes entre contenido binario, streams, cadenas base64, URL y archivos, y puede redimensionar imágenes a un ancho máximo.
- **ImageFilter** - Aplica efectos visuales a una imagen, como ajuste de opacidad, desenfoque, marca de agua y filtros únicos.
- **QRCodeRender** - Genera códigos QR a partir de cualquier contenido de texto y los guarda como archivos base64 o binarios.

Todas las clases implementan `IDisposable` y deben usarse con la instrucción `using`.

### ImageRender

Está en el espacio de nombres `Rochas.ImageGenerator`. El constructor recibe un valor `ImageFormatEnum` que define el formato de codificación (Jpg, Png, Bmp, Gif o WebP).

Métodos base64:

- `GetImageBase64Content(byte[] imageBytes, int maxWidth = 0)`
- `GetImageBase64Content(Stream imageStream, int maxWidth = 0)`
- `GetImageBase64Content(Image imageBitmap)`
- `GetImageOnUrlBase64Content(string imageUrl, int maxWidth = 0)` (asíncrono)
- `GetImageOnUrlBase64ContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageOnFileSystemBase64Content(string filePath, int maxWidth = 0)`
- `GetImageOnSiteHeaderBase64Content(string siteUrl, int maxWidth = 0)` (asíncrono, lee la imagen de cabecera de OpenGraph)

Métodos binarios:

- `GetImageBinaryContent(string base64Image, int maxWidth = 0)`
- `GetImageBinaryContent(Image imageBitmap)`
- `GetImageUrlBinaryContent(string imageUrl, int maxWidth = 0)` (asíncrono)
- `GetImageUrlBinaryContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageFileBinaryContent(string filePath, int maxWidth = 0)`

Métodos de archivo:

- `SaveBase64ImageFile(string filePath, string base64Image)`
- `SaveBinaryImageFile(string filePath, byte[] imageBytes)` (escribe el texto base64 en el archivo)

### ImageFilter

Está en el espacio de nombres `Rochas.ImageGenerator.Filters`. Se puede instanciar con `new ImageFilter()` o con el constructor `ImageFilter(ImageFormatEnum)` para definir el formato de salida.

- `AjustOpacity(byte[] imageContent, int opacityPercent)` - Ajusta la opacidad (0 a 100).
- `BlurImage(byte[] imageContent, int horizontalPosition, int verticalPosition, int width, int height, ImageFilterLevelEnum level)` - Aplica un desenfoque gaussiano a una región rectangular.
- `BlurImage(byte[] imageContent, double horizontalPercent, double verticalPercent, ImageFilterLevelEnum level)` - Desenfoca una región definida por porcentajes.
- `RenderWaterMarkedImage(byte[] imageContent, byte[] waterMarkContent, double percPosX, double percPosY)` - Dibuja una marca de agua sobre la imagen.
- `RenderWaterMarkedImage(string base64ImageContent, string base64WaterMarkContent, int percPosX, int percPosY)` - Igual que el anterior, trabajando con cadenas base64.
- `ApplySingleFilter(byte[] imageContent, ImageFilterTypeEnum filterType, ImageFilterLevelEnum? level = null)` - Aplica un único filtro.

Valores de `ImageFilterTypeEnum`: `Grayscale`, `Sefia`, `ColorInvert`, `Lightness`, `OilPaint`, `AutoFilter`.
Valores de `ImageFilterLevelEnum`: `Light`, `Medium`, `Hard`.

### QRCodeRender

Está en el espacio de nombres `Rochas.ImageGenerator`. Renderiza un código QR en formato PNG y lo devuelve como una cadena base64.

- `GetQRCodeBase64Content(string textContent, int pixels = 5)` - Devuelve el contenido base64 del código QR.
- `GetQRCodeBinaryContent(string textContent, int size = 5)` - Devuelve el contenido base64 del código QR.
- `SaveQRCodeBase64File(string filePath, string base64Content)` - Guarda el código QR como un archivo de imagen binaria.
- `SaveQRCodeBinaryFile(string filePath, byte[] binaryContent)` - Guarda el código QR como un archivo de texto base64.

### Inicio rápido

```csharp
using System;
using System.IO;
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;

// 1. Create an ImageRender for PNG format
using var render = new ImageRender(ImageFormatEnum.Png);

// Convert an image file to base64, resizing it to a maximum width of 800px
string base64Image = render.GetImageBase64Content(File.ReadAllBytes("photo.jpg"), maxWidth: 800);

// Save the generated content as a PNG file
render.SaveBase64ImageFile("photo.png", base64Image);

// 2. Apply a grayscale filter using ImageFilter
using var filter = new ImageFilter(ImageFormatEnum.Png);

byte[] filteredBytes = filter.ApplySingleFilter(
    Convert.FromBase64String(base64Image),
    ImageFilterTypeEnum.Grayscale,
    ImageFilterLevelEnum.Hard);

string filteredBase64 = render.GetImageBase64Content(filteredBytes);

// 3. Generate a QR code
using var qr = new QRCodeRender();

string qrBase64 = qr.GetQRCodeBase64Content("https://github.com/rocha83/ImageGenerator");
qr.SaveQRCodeBase64File("qrcode.png", qrBase64);
```

### Instalación

Agregue el paquete a su proyecto con la CLI de .NET:

```bash
dotnet add package Rochas.ImageGenerator
```

O instálelo a través del Administrador de Paquetes NuGet en Visual Studio.

### Requisitos

- Runtime compatible con .NET Standard 2.1 (.NET Core 3.0+, .NET 5+ o posterior)

### Licencia

Este proyecto se distribuye bajo la Licencia Pública General de GNU v2. Consulte el archivo LICENSE para obtener más detalles.

---

## Deutsch

Rochas.ImageGenerator ist eine einfache .NET-Bibliothek zum Erzeugen von base64-kodierten Bildern und QR-Codes. Sie basiert auf SixLabors.ImageSharp, QRCoder-ImageSharp und OpenGraph-Net und zielt auf netstandard2.1 ab, sodass sie in .NET Core 3.0+, .NET 5+ und neueren .NET-Laufzeiten verwendet werden kann.

### Was die Bibliothek tut

Die Bibliothek stellt drei Hauptklassen bereit:

- **ImageRender** - Die Kernklasse. Sie konvertiert Bilder zwischen binärem Inhalt, Streams, base64-Strings, URLs und Dateien und kann Bilder auf eine maximale Breite skalieren.
- **ImageFilter** - Wendet visuelle Effekte auf ein Bild an, z. B. Deckkraftanpassung, Weichzeichnung, Wasserzeichen und einzelne Filter.
- **QRCodeRender** - Erzeugt QR-Codes aus beliebigem Textinhalt und speichert sie als base64- oder Binärdateien.

Alle Klassen implementieren `IDisposable` und sollten mit der `using`-Anweisung verwendet werden.

### ImageRender

Befindet sich im Namespace `Rochas.ImageGenerator`. Der Konstruktor erhält einen `ImageFormatEnum`-Wert, der das Kodierungsformat festlegt (Jpg, Png, Bmp, Gif oder WebP).

base64-Methoden:

- `GetImageBase64Content(byte[] imageBytes, int maxWidth = 0)`
- `GetImageBase64Content(Stream imageStream, int maxWidth = 0)`
- `GetImageBase64Content(Image imageBitmap)`
- `GetImageOnUrlBase64Content(string imageUrl, int maxWidth = 0)` (asynchron)
- `GetImageOnUrlBase64ContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageOnFileSystemBase64Content(string filePath, int maxWidth = 0)`
- `GetImageOnSiteHeaderBase64Content(string siteUrl, int maxWidth = 0)` (asynchron, liest das OpenGraph-Kopfzeilenbild)

Binärmethoden:

- `GetImageBinaryContent(string base64Image, int maxWidth = 0)`
- `GetImageBinaryContent(Image imageBitmap)`
- `GetImageUrlBinaryContent(string imageUrl, int maxWidth = 0)` (asynchron)
- `GetImageUrlBinaryContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageFileBinaryContent(string filePath, int maxWidth = 0)`

Dateimethoden:

- `SaveBase64ImageFile(string filePath, string base64Image)`
- `SaveBinaryImageFile(string filePath, byte[] imageBytes)` (schreibt den base64-Text in die Datei)

### ImageFilter

Befindet sich im Namespace `Rochas.ImageGenerator.Filters`. Er kann mit `new ImageFilter()` oder mit dem Konstruktor `ImageFilter(ImageFormatEnum)` instanziiert werden, um das Ausgabeformat festzulegen.

- `AjustOpacity(byte[] imageContent, int opacityPercent)` - Passt die Deckkraft an (0 bis 100).
- `BlurImage(byte[] imageContent, int horizontalPosition, int verticalPosition, int width, int height, ImageFilterLevelEnum level)` - Wendet eine Gaußsche Weichzeichnung auf eine rechteckige Region an.
- `BlurImage(byte[] imageContent, double horizontalPercent, double verticalPercent, ImageFilterLevelEnum level)` - Weichzeichnet eine Region, die in Prozentwerten definiert ist.
- `RenderWaterMarkedImage(byte[] imageContent, byte[] waterMarkContent, double percPosX, double percPosY)` - Zeichnet ein Wasserzeichen über das Bild.
- `RenderWaterMarkedImage(string base64ImageContent, string base64WaterMarkContent, int percPosX, int percPosY)` - Wie oben, aber mit base64-Strings.
- `ApplySingleFilter(byte[] imageContent, ImageFilterTypeEnum filterType, ImageFilterLevelEnum? level = null)` - Wendet einen einzelnen Filter an.

Werte von `ImageFilterTypeEnum`: `Grayscale`, `Sefia`, `ColorInvert`, `Lightness`, `OilPaint`, `AutoFilter`.
Werte von `ImageFilterLevelEnum`: `Light`, `Medium`, `Hard`.

### QRCodeRender

Befindet sich im Namespace `Rochas.ImageGenerator`. Er rendert einen QR-Code im PNG-Format und gibt ihn als base64-String zurück.

- `GetQRCodeBase64Content(string textContent, int pixels = 5)` - Gibt den base64-Inhalt des QR-Codes zurück.
- `GetQRCodeBinaryContent(string textContent, int size = 5)` - Gibt den base64-Inhalt des QR-Codes zurück.
- `SaveQRCodeBase64File(string filePath, string base64Content)` - Speichert den QR-Code als binäre Bilddatei.
- `SaveQRCodeBinaryFile(string filePath, byte[] binaryContent)` - Speichert den QR-Code als base64-Textdatei.

### Schnellstart

```csharp
using System;
using System.IO;
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;

// 1. Create an ImageRender for PNG format
using var render = new ImageRender(ImageFormatEnum.Png);

// Convert an image file to base64, resizing it to a maximum width of 800px
string base64Image = render.GetImageBase64Content(File.ReadAllBytes("photo.jpg"), maxWidth: 800);

// Save the generated content as a PNG file
render.SaveBase64ImageFile("photo.png", base64Image);

// 2. Apply a grayscale filter using ImageFilter
using var filter = new ImageFilter(ImageFormatEnum.Png);

byte[] filteredBytes = filter.ApplySingleFilter(
    Convert.FromBase64String(base64Image),
    ImageFilterTypeEnum.Grayscale,
    ImageFilterLevelEnum.Hard);

string filteredBase64 = render.GetImageBase64Content(filteredBytes);

// 3. Generate a QR code
using var qr = new QRCodeRender();

string qrBase64 = qr.GetQRCodeBase64Content("https://github.com/rocha83/ImageGenerator");
qr.SaveQRCodeBase64File("qrcode.png", qrBase64);
```

### Installation

Fügen Sie das Paket mit der .NET-CLI zu Ihrem Projekt hinzu:

```bash
dotnet add package Rochas.ImageGenerator
```

Oder installieren Sie es über den NuGet-Paket-Manager in Visual Studio.

### Anforderungen

- .NET Standard 2.1-kompatible Laufzeit (.NET Core 3.0+, .NET 5+ oder neuer)

### Lizenz

Dieses Projekt wird unter der GNU General Public License v2 vertrieben. Weitere Einzelheiten finden Sie in der Datei LICENSE.

---

## Français

Rochas.ImageGenerator est une bibliothèque .NET simple qui génère des images encodées en base64 et des codes QR. Elle est construite sur SixLabors.ImageSharp, QRCoder-ImageSharp et OpenGraph-Net, et cible netstandard2.1, ce qui permet de l'utiliser avec .NET Core 3.0+, .NET 5+ et les versions plus récentes de .NET.

### Ce que fait la bibliothèque

La bibliothèque fournit trois classes principales :

- **ImageRender** - La classe principale. Elle convertit les images entre contenu binaire, flux, chaînes base64, URL et fichiers, et peut redimensionner les images à une largeur maximale.
- **ImageFilter** - Applique des effets visuels à une image, comme le réglage de l'opacité, le flou, le filigrane et les filtres simples.
- **QRCodeRender** - Génère des codes QR à partir de n'importe quel contenu texte et les enregistre en fichiers base64 ou binaires.

Toutes les classes implémentent `IDisposable` et doivent être utilisées avec l'instruction `using`.

### ImageRender

Située dans l'espace de noms `Rochas.ImageGenerator`. Le constructeur reçoit une valeur `ImageFormatEnum` qui définit le format d'encodage (Jpg, Png, Bmp, Gif ou WebP).

Méthodes base64 :

- `GetImageBase64Content(byte[] imageBytes, int maxWidth = 0)`
- `GetImageBase64Content(Stream imageStream, int maxWidth = 0)`
- `GetImageBase64Content(Image imageBitmap)`
- `GetImageOnUrlBase64Content(string imageUrl, int maxWidth = 0)` (asynchrone)
- `GetImageOnUrlBase64ContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageOnFileSystemBase64Content(string filePath, int maxWidth = 0)`
- `GetImageOnSiteHeaderBase64Content(string siteUrl, int maxWidth = 0)` (asynchrone, lit l'image d'en-tête OpenGraph)

Méthodes binaires :

- `GetImageBinaryContent(string base64Image, int maxWidth = 0)`
- `GetImageBinaryContent(Image imageBitmap)`
- `GetImageUrlBinaryContent(string imageUrl, int maxWidth = 0)` (asynchrone)
- `GetImageUrlBinaryContentSync(string imageUrl, int maxWidth = 0)`
- `GetImageFileBinaryContent(string filePath, int maxWidth = 0)`

Méthodes de fichier :

- `SaveBase64ImageFile(string filePath, string base64Image)`
- `SaveBinaryImageFile(string filePath, byte[] imageBytes)` (écrit le texte base64 dans le fichier)

### ImageFilter

Située dans l'espace de noms `Rochas.ImageGenerator.Filters`. Elle peut être instanciée avec `new ImageFilter()` ou avec le constructeur `ImageFilter(ImageFormatEnum)` pour définir le format de sortie.

- `AjustOpacity(byte[] imageContent, int opacityPercent)` - Règle l'opacité (0 à 100).
- `BlurImage(byte[] imageContent, int horizontalPosition, int verticalPosition, int width, int height, ImageFilterLevelEnum level)` - Applique un flou gaussien à une région rectangulaire.
- `BlurImage(byte[] imageContent, double horizontalPercent, double verticalPercent, ImageFilterLevelEnum level)` - Floute une région définie en pourcentages.
- `RenderWaterMarkedImage(byte[] imageContent, byte[] waterMarkContent, double percPosX, double percPosY)` - Dessine un filigrane sur l'image.
- `RenderWaterMarkedImage(string base64ImageContent, string base64WaterMarkContent, int percPosX, int percPosY)` - Identique au précédent, mais avec des chaînes base64.
- `ApplySingleFilter(byte[] imageContent, ImageFilterTypeEnum filterType, ImageFilterLevelEnum? level = null)` - Applique un seul filtre.

Valeurs de `ImageFilterTypeEnum` : `Grayscale`, `Sefia`, `ColorInvert`, `Lightness`, `OilPaint`, `AutoFilter`.
Valeurs de `ImageFilterLevelEnum` : `Light`, `Medium`, `Hard`.

### QRCodeRender

Située dans l'espace de noms `Rochas.ImageGenerator`. Elle génère un code QR au format PNG et le retourne sous forme de chaîne base64.

- `GetQRCodeBase64Content(string textContent, int pixels = 5)` - Retourne le contenu base64 du code QR.
- `GetQRCodeBinaryContent(string textContent, int size = 5)` - Retourne le contenu base64 du code QR.
- `SaveQRCodeBase64File(string filePath, string base64Content)` - Enregistre le code QR sous forme de fichier image binaire.
- `SaveQRCodeBinaryFile(string filePath, byte[] binaryContent)` - Enregistre le code QR sous forme de fichier texte base64.

### Démarrage rapide

```csharp
using System;
using System.IO;
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;

// 1. Create an ImageRender for PNG format
using var render = new ImageRender(ImageFormatEnum.Png);

// Convert an image file to base64, resizing it to a maximum width of 800px
string base64Image = render.GetImageBase64Content(File.ReadAllBytes("photo.jpg"), maxWidth: 800);

// Save the generated content as a PNG file
render.SaveBase64ImageFile("photo.png", base64Image);

// 2. Apply a grayscale filter using ImageFilter
using var filter = new ImageFilter(ImageFormatEnum.Png);

byte[] filteredBytes = filter.ApplySingleFilter(
    Convert.FromBase64String(base64Image),
    ImageFilterTypeEnum.Grayscale,
    ImageFilterLevelEnum.Hard);

string filteredBase64 = render.GetImageBase64Content(filteredBytes);

// 3. Generate a QR code
using var qr = new QRCodeRender();

string qrBase64 = qr.GetQRCodeBase64Content("https://github.com/rocha83/ImageGenerator");
qr.SaveQRCodeBase64File("qrcode.png", qrBase64);
```

### Installation

Ajoutez le package à votre projet avec la CLI .NET :

```bash
dotnet add package Rochas.ImageGenerator
```

Ou installez-le via le gestionnaire de packages NuGet dans Visual Studio.

### Configuration requise

- Runtime compatible .NET Standard 2.1 (.NET Core 3.0+, .NET 5+ ou version ultérieure)

### Licence

Ce projet est distribué sous la licence publique générale GNU v2. Consultez le fichier LICENSE pour plus de détails.
