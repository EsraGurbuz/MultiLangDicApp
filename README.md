# MultiLangDicApp 🌐

A production-grade Multi-Language Dictionary & Live Translation Desktop Application built with modern C# and .NET using Clean Architecture and OOP design patterns.

## 🚀 Key Architectural Features

- **Clean Architecture & Separation of Concerns:** Rigid segregation of `Core/Models`, `Core/Interfaces`, `Services`, and `UI` layers to prevent tight coupling.
- **Interface-Based Programming (SOLID):** Decoupled business logic from UI using contracts (`IDictionaryService`, `ITranslationEngine`). Swapping out core mechanics requires zero modifications to the UI layer.
- **Thread-Safe Lazy Singleton:** Centralized in-memory data state management inside `DictionaryService` ensuring absolute thread safety and consistency.
- **Asynchronous Cloud I/O:** Fully integrated with the remote *MyMemory REST API* using non-blocking C# `async/await` and optimized `HttpClient` execution to maintain a smooth 60 FPS UI.
- **Polymorphism & Data Binding:** Clean object-oriented UI binding implemented by overriding string evaluations in Core models.

## 🛠️ Tech Stack & Requirements

- **Language:** C# 12+
- **Framework:** .NET 8.0 / 9.0 (LTS)
- **UI Platform:** Windows Forms (Event-Driven Execution)
- **External Dependencies:** Built-in System.Text.Json (Zero bloating third-party libraries)

## 📂 Project Directory Structure

```text
MultiLangDicApp/
│
├── Core/
│   ├── Interfaces/   # Application abstractions and contracts (SOLID)
│   └── Models/       # Strongly-typed data definitions (Encapsulation)
│
├── Services/         # External Cloud API integration & Singleton In-Memory operations
│
└── UI/               # Event-Driven responsive view layouts
---
```
### 🔥 Son Adım: Kodları Buluta Uçurmak (Push)

Yerel bilgisayarındaki tüm commit'ler tamamsa, terminalden şu komutlarla projeni uzak repona (GitHub) gönderebilirsin:

```powershell
# GitHub'da açtığın boş reponun linkini buraya ekle
git remote add origin <GITHUB_REPO_URL_ADRESIN>
```
# Ana dalı master/main olarak ayarla ve pushla
git branch -M master
git push -u origin master
