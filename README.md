# Rochas.ImageGenerator

[English](#english) | [Português](#português) | [Español](#español) | [Français](#français) | [Deutsch](#deutsch)

---

## English

A simple base64 image and QR code generator for .NET.

### Installation

```bash
dotnet add package Rochas.ImageGenerator
```

### Features

- Image to base64 conversion (JPG, PNG, BMP, GIF, WebP)
- Binary to base64 and base64 to binary conversion
- Image resizing with max width constraint
- QR code generation as base64 or binary
- Image opacity adjustment
- Gaussian blur filter with region and level control
- Watermark overlay on images
- Image filters: Grayscale, Sepia, Color Invert, Oil Paint, Lightness
- OpenGraph image extraction from URLs
- Image loading from file system or remote URLs

### Usage

```csharp
using Rochas.ImageGenerator;
using Rochas.ImageGenerator.Enumerators;

// Image base64 conversion
var imageRender = new ImageRender(ImageFormatEnum.Png);
string base64 = imageRender.GetImageBase64Content(imageBytes);

// QR code generation
var qrRender = new QRCodeRender();
string qrBase64 = qrRender.GetQRCodeBase64Content("https://example.com");

// Image filter
using var filter = new ImageFilter();
byte[] filtered = filter.AjustOpacity(imageBytes, 50);
```

### Requirements

- netstandard2.1

### License

GNU General Public License v2.0 - see [LICENSE](LICENSE) for details.

---

## Português

Um gerador simples de imagens base64 e QR code para .NET.

### Instalação

```bash
dotnet add package Rochas.ImageGenerator
```

### Funcionalidades

- Conversão de imagem para base64 (JPG, PNG, BMP, GIF, WebP)
- Conversão binário para base64 e base64 para binário
- Redimensionamento de imagem com restrição de largura máxima
- Geração de QR code como base64 ou binário
- Ajuste de opacidade de imagem
- Filtro de desfoque gaussiano com controle de região e nível
- Sobreposição de marca d'água em imagens
- Filtros de imagem: Tons de cinza, Sépia, Inversão de cor, Pintura a óleo, Clareamento
- Extração de imagens OpenGraph de URLs
- Carregamento de imagens do sistema de arquivos ou URLs remotas

### Requisitos

- netstandard2.1

### Licença

GNU General Public License v2.0 - veja [LICENSE](LICENSE) para detalhes.

---

## Español

Un generador simple de imágenes base64 y códigos QR para .NET.

### Instalación

```bash
dotnet add package Rochas.ImageGenerator
```

### Características

- Conversión de imagen a base64 (JPG, PNG, BMP, GIF, WebP)
- Conversión de binario a base64 y base64 a binario
- Redimensionamiento de imagen con restricción de ancho máximo
- Generación de códigos QR como base64 o binario
- Ajuste de opacidad de imagen
- Filtro de desenfoque gaussiano con control de región y nivel
- Superposición de marca de agua en imágenes
- Filtros de imagen: Escala de grises, Sepia, Inversión de color, Pintura al óleo, Claridad
- Extracción de imágenes OpenGraph de URLs
- Carga de imágenes desde sistema de archivos o URLs remotas

### Requisitos

- netstandard2.1

### Licencia

GNU General Public License v2.0 - consulte [LICENSE](LICENSE) para más detalles.

---

## Français

Un générateur simple d'images base64 et de codes QR pour .NET.

### Installation

```bash
dotnet add package Rochas.ImageGenerator
```

### Fonctionnalités

- Conversion d'image en base64 (JPG, PNG, BMP, GIF, WebP)
- Conversion binaire en base64 et base64 en binaire
- Redimensionnement d'image avec contrainte de largeur maximale
- Génération de codes QR en base64 ou binaire
- Ajustement de l'opacité de l'image
- Filtre de flou gaussien avec contrôle de région et de niveau
- Superposition de filigrane sur les images
- Filtres d'image : Niveaux de gris, Sépia, Inversion de couleur, Peinture à l'huile, Luminosité
- Extraction d'images OpenGraph depuis des URLs
- Chargement d'images depuis le système de fichiers ou des URLs distantes

### Prérequis

- netstandard2.1

### Licence

GNU General Public License v2.0 - voir [LICENSE](LICENSE) pour les détails.

---

## Deutsch

Ein einfacher Base64-Bild- und QR-Code-Generator für .NET.

### Installation

```bash
dotnet add package Rochas.ImageGenerator
```

### Funktionen

- Bild-zu-Base64-Konvertierung (JPG, PNG, BMP, GIF, WebP)
- Binär-zu-Base64- und Base64-zu-Binär-Konvertierung
- Bildskalierung mit Maximalbreiten-Beschränkung
- QR-Code-Generierung als Base64 oder Binär
- Bild-Opazitätsanpassung
- Gaußscher Weichzeichnungsfilter mit Regionen- und Stufensteuerung
- Wasserzeichen-Überlagerung auf Bildern
- Bildfilter: Graustufen, Sepia, Farbinvertierung, Ölgemälde, Helligkeit
- OpenGraph-Bildextraktion aus URLs
- Bildladung aus dem Dateisystem oder remote URLs

### Anforderungen

- netstandard2.1

### Lizenz

GNU General Public License v2.0 - siehe [LICENSE](LICENSE) für Details.
