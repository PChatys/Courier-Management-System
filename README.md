# 📦 Aplikacja Firmy Kurierskiej

Webowy system do zarządzania obsługą firmy kurierskiej, stworzony w technologii **ASP.NET Core Razor Pages (C#)** z wykorzystaniem relacyjnej bazy danych **Microsoft SQL Server**[cite: 131, 132].

> **O projekcie:** Jest to moja **druga aplikacja bazodanowa stworzona na studiach inżynierskich** w języku C#, zrealizowana w ramach nauki projektowania aplikacji webowych oraz pracy z relacyjnymi bazami danych (operacje CRUD, relacje między tabelami, wielotabelowe złączenia `INNER JOIN`, filtrowanie, sortowanie rekordów oraz parametryzacja zapytań chroniąca przed SQL Injection)[cite: 131, 132].

---

## 🚀 Funkcjonalności systemu

Aplikacja podzielona jest na cztery główne moduły zarządzania[cite: 131, 132]:

1. **👥 Klienci (`Pages/Clients`)**
   * Przeglądanie listy klientów wraz z liczbą nadanych przesyłek oraz wyszukiwaniem
   * Dodawanie, edycja i usuwanie danych klientów (dane adresowe i kontaktowe)
   * Podgląd historii przesyłek powiązanych z wybranym klientem
2. **🚚 Kurierzy (`Pages/Delivery`)**
   * Zarządzanie bazą zatrudnionych kurierów (dodawanie, edycja, usuwanie, wyszukiwanie)
   * Podgląd liczby oraz szczegółów **aktualnych zleceń** i **wszystkich zleceń** przypisanych do danego kuriera
3. **📦 Przesyłki (`Pages/Box`)**
   * Rejestracja nowych przesyłek (nadawca, odbiorca, waga, wymiary, cena, adres dostawy)
   * Szybka zmiana statusu przesyłki bezpośrednio z tabeli (*Dostawa*, *W doręczeniu*, *Dostarczono*) wraz z automatycznym uzupełnianiem daty dostarczenia
   * Edycja, usuwanie oraz wyszukiwanie paczek
4. **📋 Zlecenia (`Pages/Orders`)**
   * Przypisywanie przesyłek do konkretnych kurierów
   * Wyszukiwanie oraz sortowanie zleceń
   * Możliwość edycji zlecenia, cofnięcia jego realizacji lub usunięcia[cite: 131, 132]

---

## 🛠️ Technologie i architektura

* **Język:** C#
* **Framework:** ASP.NET Core Razor Pages (.NET 8.0 / pierwotnie .NET 5.0)
* **Baza danych:** Microsoft SQL Server (T-SQL)
* **Dostęp do danych:** ADO.NET (`System.Data.SqlClient` – bezpośrednia obsługa `SqlConnection`, `SqlCommand`, `SqlDataReader`, zwalnianie zasobów przez bloki `using`)
* **Bezpieczeństwo:** Zapytania parametryzowane (`SqlParameter`) ograniczające podatność na ataki SQL Injection
* **Frontend:** HTML5, CSS3, Bootstrap, jQuery[cite: 131]

---

## 📸 Podgląd aplikacji (Zrzuty ekranu)

| Widok / Moduł | Zrzut ekranu |
| :--- | :---: |
| **Schemat bazy danych (ERD)**<br>Relacje pomiędzy tabelami `Klienci`, `Przesylki`, `Zlecenia` oraz `Kurierzy` | <img width="1034" height="678" alt="1c48e0fa-3d10-4e07-8200-6a2bcf813d6b" src="https://github.com/user-attachments/assets/b1a830a6-eada-4a0c-9fd5-b4e79decc845" />
 |
| **Moduł Klienci (`Pages/Clients`)**<br>Lista klientów, wyszukiwarka oraz podgląd powiązanych przesyłek | <img width="1339" height="806" alt="559743b9-fd04-4be2-8a30-dd28b56e582d" src="https://github.com/user-attachments/assets/f6a9a3cc-984b-4ace-a316-0b9cabc02ad1" />
 |
| **Moduł Kurierzy (`Pages/Delivery`)**<br>Lista kurierów oraz podgląd aktualnych i wszystkich zleceń | <img width="1245" height="781" alt="223c785c-6c71-412c-9535-bb3dd47f7cdd" src="https://github.com/user-attachments/assets/0725489a-a082-4e1b-9c58-fe4846cdc616" />
 |
| **Moduł Przesyłki (`Pages/Box`)**<br>Rejestracja paczek oraz szybka zmiana statusu doręczenia | <img width="1692" height="671" alt="e1d60e80-3f1a-4513-8c49-d97d5f5016be" src="https://github.com/user-attachments/assets/7c3dc980-5bca-4f6e-91a9-e76518b292a3" />
 |
| **Moduł Zlecenia (`Pages/Orders`)**<br>Przypisywanie przesyłek do kurierów, sortowanie i filtrowanie | <img width="1639" height="555" alt="6f1d7a59-5d9c-45a4-a296-c4caac107c33" src="https://github.com/user-attachments/assets/959a9268-1e74-45a2-9e9d-d06059d60086" />
 |

---

## 🗄️ Struktura bazy danych

Baza danych składa się z **4 powiązanych tabel**: `Klienci`, `Kurierzy`, `Przesylki` oraz `Zlecenia`[cite: 131].

### Opis tabel i kolumn

#### 1. Tabela `Klienci`
Przechowuje dane nadawców oraz odbiorców przesyłek[cite: 131].

| Kolumna | Typ danych | Klucz / Ograniczenia | Opis |
| :--- | :--- | :--- | :--- |
| `ID_Klienta` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unikalny identyfikator klienta |
| `Imie` | `NVARCHAR(50)` | `NOT NULL` | Imię klienta |
| `Nazwisko` | `NVARCHAR(50)` | `NOT NULL` | Nazwisko klienta |
| `Adres` | `NVARCHAR(100)` | `NOT NULL` | Ulica i numer domu/mieszkania |
| `Kod_Pocztowy` | `VARCHAR(10)` | `NOT NULL` | Kod pocztowy (np. `84-230`) |
| `Miasto` | `NVARCHAR(50)` | `NOT NULL` | Miejscowość |
| `Telefon` | `VARCHAR(15)` | `NOT NULL` | Numer telefonu kontaktowego |
| `Email` | `NVARCHAR(100)` | `NULL` | Adres e-mail klienta[cite: 131] |

#### 2. Tabela `Kurierzy`
Przechowuje dane zatrudnionych kurierów realizujących zlecenia[cite: 131].

| Kolumna | Typ danych | Klucz / Ograniczenia | Opis |
| :--- | :--- | :--- | :--- |
| `ID_Kuriera` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unikalny identyfikator kuriera |
| `Imie` | `NVARCHAR(50)` | `NOT NULL` | Imię kuriera |
| `Nazwisko` | `NVARCHAR(50)` | `NOT NULL` | Nazwisko kuriera |
| `Telefon` | `VARCHAR(15)` | `NOT NULL` | Numer telefonu służbowego |
| `Email` | `NVARCHAR(100)` | `NULL` | Adres e-mail kuriera[cite: 131] |

#### 3. Tabela `Przesylki`
Przechowuje szczegółowe informacje o zarejestrowanych paczkach i ich statusie[cite: 131].

| Kolumna | Typ danych | Klucz / Ograniczenia | Opis |
| :--- | :--- | :--- | :--- |
| `ID_Przesylki` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unikalny numer przesyłki |
| `ID_nadawcy` | `INT` | `FOREIGN KEY -> Klienci(ID_Klienta)` | Identyfikator klienta nadającego paczkę |
| `ID_Klienta` | `INT` | `FOREIGN KEY -> Klienci(ID_Klienta)` | Identyfikator klienta odbierającego paczkę |
| `Data_nadania` | `DATE` | `NOT NULL` | Data nadania przesyłki |
| `Data_dostarczenia` | `DATE` | `NULL` | Data doręczenia (uzupełniana po dostarczeniu) |
| `Status` | `NVARCHAR(50)` | `NOT NULL` | Status paczki (np. `Nadano`, `W doręczeniu`, `Dostarczono`) |
| `Waga` | `DECIMAL(10,2)` | `NOT NULL` | Waga paczki w kilogramach |
| `Wymiary` | `VARCHAR(30)` | `NOT NULL` | Wymiary paczki (np. `30x45x50`) |
| `Adres_odbiorcy` | `NVARCHAR(100)` | `NOT NULL` | Docelowy adres doręczenia |
| `Kod_pocztowy` | `VARCHAR(10)` | `NOT NULL` | Kod pocztowy odbiorcy |
| `Miasto_odbiorcy` | `NVARCHAR(50)` | `NOT NULL` | Miasto docelowe |
| `Cena` | `DECIMAL(10,2)` | `NOT NULL` | Koszt nadania przesyłki[cite: 131] |

#### 4. Tabela `Zlecenia`
Łączy zarejestrowane przesyłki z kurierami odpowiedzialnymi za ich doręczenie[cite: 131].

| Kolumna | Typ danych | Klucz / Ograniczenia | Opis |
| :--- | :--- | :--- | :--- |
| `ID_Zlecenia` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unikalny numer zlecenia |
| `ID_Przesylki` | `INT` | `FOREIGN KEY -> Przesylki(ID_Przesylki)` | Przypisana przesyłka |
| `ID_Kuriera` | `INT` | `FOREIGN KEY -> Kurierzy(ID_Kuriera)` | Kurier realizujący zlecenie[cite: 131] |

---

### Skrypt SQL tworzący strukturę bazy (T-SQL)

```sql
CREATE DATABASE FirmaKurierskaDB;
GO

USE FirmaKurierskaDB;
GO

CREATE TABLE Klienci (
    ID_Klienta INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(50) NOT NULL,
    Adres NVARCHAR(100) NOT NULL,
    Kod_Pocztowy VARCHAR(10) NOT NULL,
    Miasto NVARCHAR(50) NOT NULL,
    Telefon VARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Kurierzy (
    ID_Kuriera INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(50) NOT NULL,
    Telefon VARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Przesylki (
    ID_Przesylki INT IDENTITY(1,1) PRIMARY KEY,
    ID_nadawcy INT NOT NULL,
    ID_Klienta INT NOT NULL,
    Data_nadania DATE NOT NULL,
    Data_dostarczenia DATE NULL,
    Status NVARCHAR(50) NOT NULL,
    Waga DECIMAL(10, 2) NOT NULL,
    Wymiary VARCHAR(30) NOT NULL,
    Adres_odbiorcy NVARCHAR(100) NOT NULL,
    Kod_pocztowy VARCHAR(10) NOT NULL,
    Miasto_odbiorcy NVARCHAR(50) NOT NULL,
    Cena DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Przesylki_Nadawca FOREIGN KEY (ID_nadawcy) REFERENCES Klienci(ID_Klienta),
    CONSTRAINT FK_Przesylki_Odbiorca FOREIGN KEY (ID_Klienta) REFERENCES Klienci(ID_Klienta)
);

CREATE TABLE Zlecenia (
    ID_Zlecenia INT IDENTITY(1,1) PRIMARY KEY,
    ID_Przesylki INT NOT NULL,
    ID_Kuriera INT NOT NULL,
    CONSTRAINT FK_Zlecenia_Przesylki FOREIGN KEY (ID_Przesylki) REFERENCES Przesylki(ID_Przesylki),
    CONSTRAINT FK_Zlecenia_Kurierzy FOREIGN KEY (ID_Kuriera) REFERENCES Kurierzy(ID_Kuriera)
);
```[cite: 131]

---

## 📈 Możliwe kierunki rozwoju

* Przeniesienie *Connection String* do pliku konfiguracyjnego `appsettings.json` i wstrzykiwanie go przez `IConfiguration`
* Wydzielenie zapytań bazodanowych z klas `PageModel` do dedykowanej warstwy dostępu do danych (wzorzec **Repository**)
* Zastosowanie operacji asynchronicznych (`async/await` – `OpenAsync()`, `ExecuteReaderAsync()`)
* Wdrożenie uwierzytelniania i autoryzacji użytkowników z podziałem na role (Administrator, Kurier)

---

## ⚙️ Jak uruchomić projekt lokalnie

1. Sklonuj repozytorium:
   ```bash
   git clone [https://github.com/PChatys/Courier-Management-System.git](https://github.com/PChatys/Courier-Management-System.git)
   ```
2. Utwórz bazę danych w **SQL Server Management Studio (SSMS)** lub **Visual Studio (SQL Server Object Explorer)**, uruchamiając powyższy skrypt SQL[cite: 131].
3. Skonfiguruj *Connection String* do swojej lokalnej instancji SQL Server w plikach projektu (w katalogu `Pages/` lub w `appsettings.json`)[cite: 131].
4. Otwórz plik `Aplikacja_Firmy_Kurierskiej.sln` w **Visual Studio 2022** i uruchom aplikację przyciskiem **IIS Express** (`F5`)[cite: 131].
