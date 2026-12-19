# Galutinė projekto ataskaita: Restoranų katalogas

Restoranų, jų meniu, patiekalų ir atsiliepimų valdymo sistema. Sudaro ASP.NET Core REST API (PostgreSQL) ir React vieno puslapio klientas.

## Turinys

1. [Sprendžiamo uždavinio aprašymas](#1-sprendžiamo-uždavinio-aprašymas)
2. [Sistemos architektūra](#2-sistemos-architektūra)
3. [Naudotojo sąsajos projektas](#3-naudotojo-sąsajos-projektas)
4. [Išvados](#5-išvados)
5. [Paleidimas](#6-paleidimas)

---

## 1. Sprendžiamo uždavinio aprašymas

### 1.1. Sistemos paskirtis

Žmonės nori greitai rasti restoraną, peržiūrėti jo meniu ir sužinoti, kaip kiti vertina konkretų patiekalą. Restoranų savininkai nori patys skelbti ir atnaujinti savo meniu. Sistema šias dvi puses sujungia vienoje vietoje:

- lankytojai naršo patvirtintus restoranus, filtruoja meniu pagal kainą ir vertinimus, skaito atsiliepimus apie **kiekvieną patiekalą** (ne tik apie restoraną);
- registruoti naudotojai rašo patiekalų atsiliepimus ir kuria savo restoranus;
- administratorius tvirtina naujus restoranus ir šalina netinkamą turinį bei naudotojus, todėl viešas katalogas išlieka patikimas.

### 1.2. Naudotojų rolės

| Rolė                       | Aprašymas                                                                                        |
| -------------------------- | ------------------------------------------------------------------------------------------------ |
| Svečias                    | Neprisijungęs lankytojas. Gali tik skaityti viešą turinį.                                        |
| Naudotojas (`User`)        | Prisiregistravęs naudotojas. Gali rašyti atsiliepimus ir kurti restoranus.                       |
| Savininkas                 | Naudotojas, kuris yra restorano `OwnerId`. Tai ne atskira rolė, o teisė valdyti savo restoranus. |
| Administratorius (`Admin`) | Valdo visus restoranus, atsiliepimus ir naudotojus, tvirtina restoranus.                         |

### 1.3. Funkciniai reikalavimai

**Autentifikacija ir paskyra**

| Nr. | Reikalavimas                                                                                                                              | Kas gali             |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------- | -------------------- |
| F1  | Registruotis nurodant naudotojo vardą (3–50 simbolių), el. paštą ir slaptažodį (8–100 simbolių). El. paštas ir vardas turi būti unikalūs. | Svečias              |
| F2  | Prisijungti ir atsijungti. Sesija atnaujinama automatiškai (trumpai galiojantis prieigos raktas + atnaujinimo raktas).                    | Svečias / Naudotojas |
| F3  | Registracijos metu priimti naudojimo sąlygas.                                                                                             | Svečias              |

**Restoranai**

| Nr. | Reikalavimas                                                                                                                   | Kas gali                     |
| --- | ------------------------------------------------------------------------------------------------------------------------------ | ---------------------------- |
| F4  | Peržiūrėti patvirtintų restoranų sąrašą su puslapiavimu, paieška pagal pavadinimą ar adresą ir rikiavimu (A–Z, Z–A, naujausi). | Visi                         |
| F5  | Peržiūrėti restorano puslapį (aprašymas, adresas, nuotrauka). Nepatvirtintą restoraną mato tik savininkas ir administratorius. | Visi (su apribojimu)         |
| F6  | Sukurti restoraną. Naujas restoranas laukia administratoriaus patvirtinimo (administratoriaus sukurtas patvirtinamas iškart).  | Naudotojas                   |
| F7  | Redaguoti restoraną, įkelti nuotrauką, ištrinti restoraną kartu su meniu ir atsiliepimais.                                     | Savininkas, administratorius |
| F8  | Peržiūrėti savo restoranų sąrašą.                                                                                              | Naudotojas                   |
| F9  | Peržiūrėti nepatvirtintų restoranų sąrašą, patvirtinti arba atmesti (ištrinti) restoraną.                                      | Administratorius             |

**Meniu ir patiekalai**

| Nr. | Reikalavimas                                                                                                                            | Kas gali                     |
| --- | --------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------- |
| F10 | Peržiūrėti restorano meniu, sugrupuotą pagal kategorijas, su puslapiavimu.                                                              | Visi                         |
| F11 | Filtruoti meniu pagal didžiausią kainą ir „tik įvertinti patiekalai“.                                                                   | Visi                         |
| F12 | Kurti, pervadinti ir trinti meniu kategorijas.                                                                                          | Savininkas, administratorius |
| F13 | Kurti, redaguoti ir trinti patiekalus (pavadinimas, aprašymas, kaina 0–100000) ir įkelti jų nuotraukas (jpg, png, webp, gif, iki 5 MB). | Savininkas, administratorius |
| F14 | Matyti patiekalo vidutinį įvertinimą ir atsiliepimų skaičių.                                                                            | Visi                         |

**Atsiliepimai**

| Nr. | Reikalavimas                                                                                                                               | Kas gali                   |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------- |
| F15 | Peržiūrėti patiekalo atsiliepimus (naujausi pirmiau, su puslapiavimu).                                                                     | Visi                       |
| F16 | Parašyti atsiliepimą: įvertinimas 1–5 ir komentaras (iki 2000 simbolių). Vienas naudotojas gali įvertinti vieną patiekalą tik vieną kartą. | Naudotojas                 |
| F17 | Ištrinti atsiliepimą.                                                                                                                      | Autorius, administratorius |

**Administravimas**

| Nr. | Reikalavimas                                                                                   | Kas gali         |
| --- | ---------------------------------------------------------------------------------------------- | ---------------- |
| F18 | Peržiūrėti visų naudotojų sąrašą.                                                              | Administratorius |
| F19 | Ištrinti naudotoją kartu su jo turiniu. Administratorius negali ištrinti savo paties paskyros. | Administratorius |

### 1.4. Nefunkciniai reikalavimai

| Nr. | Reikalavimas                   | Kaip įgyvendinta                                                                                                      |
| --- | ------------------------------ | --------------------------------------------------------------------------------------------------------------------- |
| N1  | Saugus slaptažodžių saugojimas | BCrypt maišos funkcija                                                                                                |
| N2  | Raktų apsauga nuo XSS          | JWT ir atnaujinimo raktas saugomi tik `HttpOnly` slapukuose, naršyklės `localStorage` saugomas tik naudotojo profilis |
| N3  | Apsauga nuo CSRF               | `SameSite=Strict` slapukai ir antiforgery raktas `X-CSRF-TOKEN` antraštėje visoms ne „saugioms“ užklausoms            |
| N4  | Atnaujinimo raktų rotacija     | Kiekvienas atnaujinimo raktas vienkartinis. Pakartotinai panaudojus, atšaukiami visi naudotojo raktai                 |
| N5  | Duomenų validacija             | `DataAnnotations` serveryje, HTML atributai kliente                                                                   |
| N6  | Pritaikymas mobiliesiems       | Adaptyvus CSS (lūžio taškas 768 px), hamburger meniu                                                                  |
| N7  | Prieinamumas                   | `aria-*` atributai, modalo valdymas klaviatūra (`Esc`)                                                                |
| N8  | API dokumentacija              | OpenAPI / Swagger UI                                                                                                  |

---

## 2. Sistemos architektūra

### 2.1. Naudojamos technologijos

| Sluoksnis     | Technologija                                                              |
| ------------- | ------------------------------------------------------------------------- |
| Klientas      | React 19, React Router 7, Vite 8, lucide-react                            |
| Serveris      | ASP.NET Core (.NET 10), Entity Framework Core 10, JWT Bearer, Antiforgery |
| Duomenų bazė  | PostgreSQL (Npgsql)                                                       |
| Dokumentacija | Swashbuckle (Swagger UI), OpenAPI                                         |
| Testavimas    | Postman kolekcija (27 operacijos), Node testai puslapiavimo funkcijoms    |

### 2.2. Diegimo (deployment) diagrama

![alt text](image.png)

### 2.3. Programos sluoksniai (serveris)

```
Controllers   – HTTP, maršrutai, atsakymo kodai
   ↓
Services      – verslo logika, teisių tikrinimas (Access), DTO atvaizdavimas
   ↓
Repositories  – prieiga prie duomenų (EF Core), puslapiavimas
   ↓
PostgreSQL
```

Papildomai: `ExceptionHandlingMiddleware` (vieningas klaidų formatas), `CsrfProtectionMiddleware` (antiforgery tikrinimas), `TokenService` (JWT ir atnaujinimo raktai), `ImageService` (nuotraukų saugojimas).

### 2.4. Duomenų modelis

```mermaid
erDiagram
    users ||--o{ restaurants : "owns"
    users ||--o{ reviews : "writes"
    users ||--o{ refresh_tokens : "has"
    restaurants ||--o{ menu_categories : "has"
    menu_categories ||--o{ foods : "has"
    foods ||--o{ reviews : "receives"
```

Svarbiausi apribojimai: `users.email` ir `users.username` unikalūs, `reviews (food_id, user_id)` unikalus, `reviews.rating` tarp 1 ir 5. Visi ryšiai turi `ON DELETE CASCADE`.

### 2.5. Autentifikacijos eiga

1. Klientas gauna CSRF raktą: `GET /api/auth/csrf`.
2. `POST /api/auth/login` – serveris nustato du `HttpOnly` slapukus: `restaurant_access` (JWT, 15 min., kelias `/api`) ir `restaurant_refresh` (7 d., kelias `/api/auth`). JSON atsakyme grąžinamas tik naudotojo profilis.
3. Kiekviena `POST/PUT/DELETE` užklausa siunčia `X-CSRF-TOKEN`.
4. Gavęs `401`, klientas kviečia `POST /api/auth/refresh`, o tada pakartoja užklausą.
5. Ne naršyklės klientai gali vietoj slapukų naudoti `Authorization: Bearer` (tada CSRF raktas nereikalingas).

---

## 3. Naudotojo sąsajos projektas

Sąsajos langai pirma suprojektuoti kaip wireframe (SVG failai kataloge [`Wireframes/`](./Wireframes)), vėliau realizuoti React komponentais. Žemiau kiekvienas wireframe pateiktas šalia atitinkamos realizacijos iškarpos.

> **Pastaba:** iškarpų failai (`Screenshots/*.png`) turi būti įdėti į `Screenshots/` katalogą. Failų pavadinimai jau nurodyti žemiau.

### 3.1. Pagrindinis puslapis (`/`)

Paskirtis: restoranų paieška, rikiavimas ir naršymas. Elementai: antraštė su navigacija, pasveikinimo blokas, paieškos laukas, rikiavimo sąrašas, restoranų kortelės, puslapiavimas, poraštė.

| Wireframe                                                            | Realizacija                                       |
| -------------------------------------------------------------------- | ------------------------------------------------- |
| ![Pagrindinis puslapis – wireframe](./Wireframes/1-home-desktop.svg) | ![Pagrindinis puslapis](./Screenshots/1-home.png) |

### 3.2. Restorano puslapis (`/restaurants/:id`)

Paskirtis: restorano informacija ir meniu. Elementai: restorano antraštė su nuotrauka, mygtukas „Manage restaurant“ (savininkui ir administratoriui), kainos slankiklis ir „Only rated dishes“ filtras, patiekalų kortelės pagal kategorijas.

| Wireframe                                                                     | Realizacija                                           |
| ----------------------------------------------------------------------------- | ----------------------------------------------------- |
| ![Restorano puslapis – wireframe](./Wireframes/2-restaurant-menu-desktop.svg) | ![Restorano puslapis](./Screenshots/2-restaurant.png) |

### 3.3. Patiekalo puslapis su atsiliepimais (`/restaurants/:rid/categories/:cid/foods/:fid`)

Paskirtis: patiekalo informacija ir atsiliepimai. Elementai: nuotrauka, kaina, vidutinis įvertinimas, atsiliepimo forma (tik prisijungusiems ir dar neįvertinusiems), atsiliepimų sąrašas su trynimo mygtuku autoriui ir administratoriui.

| Wireframe                                                                 | Realizacija                                     |
| ------------------------------------------------------------------------- | ----------------------------------------------- |
| ![Patiekalo puslapis – wireframe](./Wireframes/3-food-detail-desktop.svg) | ![Patiekalo puslapis](./Screenshots/3-food.png) |

### 3.4. Mobilioji versija ir patvirtinimo langas

Žemesnėse nei 768 px ekranuose navigacija sutraukiama į hamburger meniu, kortelės išdėstomos tankesniu tinkleliu, o poraštė – vienu stulpeliu. Pavojingi veiksmai (trynimas) patvirtinami modaliniu langu.

| Wireframe                                                                        | Realizacija                                                                                        |
| -------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| ![Mobilioji versija ir modalas – wireframe](./Wireframes/4-mobile-and-modal.svg) | ![Mobilioji versija](./Screenshots/4-mobile.png) ![Patvirtinimo langas](./Screenshots/4-modal.png) |

### 3.5. Kiti langai

Šių langų atskiri wireframe nekurti, nes jie naudoja tuos pačius komponentus (`panel`, `field`, `btn`, `EntityForm`). Pateikiamos tik realizacijos iškarpos.

| Langas             | Maršrutas         | Paskirtis                                               | Iškarpa                                                |
| ------------------ | ----------------- | ------------------------------------------------------- | ------------------------------------------------------ |
| Prisijungimas      | `/login`          | El. paštas ir slaptažodis                               | ![Prisijungimas](./Screenshots/5-login.png)            |
| Registracija       | `/register`       | Paskyros sukūrimas, naudojimo sąlygų modalas            | ![Registracija](./Screenshots/6-register.png)          |
| Mano restoranai    | `/my-restaurants` | Savo restoranų sąrašas ir naujo restorano forma         | ![Mano restoranai](./Screenshots/7-my-restaurants.png) |
| Restorano valdymas | `/manage/:id`     | Restorano redagavimas, kategorijų ir patiekalų valdymas | ![Valdymas](./Screenshots/8-manage.png)                |
| Administravimas    | `/admin`          | Restoranų tvirtinimas, naudotojų šalinimas              | ![Administravimas](./Screenshots/9-admin.png)          |

### 3.6. Maršrutų prieigos taisyklės

| Maršrutas                                      | Prieiga                                         |
| ---------------------------------------------- | ----------------------------------------------- |
| `/`, `/restaurants/...`, `/login`, `/register` | Visi                                            |
| `/my-restaurants`, `/manage/:id`               | Tik prisijungę (kitaip nukreipiama į `/login`)  |
| `/admin`                                       | Tik administratorius (kitaip nukreipiama į `/`) |

## 4. Išvados

**Pasiekti rezultatai**

- Sukurta veikianti dviejų dalių sistema: REST API su 27 operacijomis ir React klientas, apimantys visus 1.3 skyriuje išvardytus funkcinius reikalavimus (F1–F19).
- Atskirtos atsakomybės: valdikliai, paslaugos ir saugyklos. Teisių taisyklės (`Access`) sutelktos vienoje vietoje, todėl jos vienodai taikomos visiems resursams.
- Autentifikacija atlikta saugiau nei įprastas „JWT `localStorage`“ sprendimas: raktai tik `HttpOnly` slapukuose, įdiegta CSRF apsauga ir atnaujinimo raktų rotacija su pakartotinio panaudojimo aptikimu.
- API nuoseklus: vienodas klaidų formatas, vieningas puslapiavimas, HATEOAS tipo `_links`, užklausų keliuose tikrinama visa tėvinių resursų grandinė (neteisinga kombinacija grąžina `404`).
- Sąsaja pritaikyta mobiliesiems ir suprojektuota iš anksto parengtų wireframe.
- API galima greitai patikrinti Postman kolekcija (visos 27 operacijos, klaidų atvejai, savaime išsivalo sukurtus duomenis).

**Susidurta su sunkumais**

- Slapukais pagrįsta autentifikacija reikalauja kruopsčiai suderinti CORS (`AllowCredentials`), slapukų kelius ir CSRF raktų gyvavimą. Raktą tenka atnaujinti po prisijungimo ir atsijungimo, nes jis susietas su sesija.
- Puslapiuojant meniu puslapiuojamos kategorijos, o ne patiekalai, todėl vieno puslapio dydis priklauso nuo kategorijų, o ne patiekalų kiekio.

**Žinomi apribojimai ir galimi patobulinimai**

- Duomenų bazė kuriama per `EnsureCreated`, migracijų nėra, todėl schemos keitimas paleistoje sistemoje reikalautų rankinio darbo.
- Nuotraukos saugomos serverio failų sistemoje. Naudojant kelis serverio egzempliorius, reikėtų bendros saugyklos (pvz., objektų saugyklos).
- Automatiniai testai aprėpia tik API per Postman ir klientinę puslapiavimo logiką. Verslo logikos vienetinių testų ir kliento komponentų testų nėra.
- Nėra apribojimo prisijungimo bandymų skaičiui (rate limiting).
- Atsiliepimai neredaguojami (galima tik ištrinti ir parašyti iš naujo).
- Nėra el. pašto patvirtinimo ir slaptažodžio atkūrimo.
- Numatyti pavyzdiniai administratoriaus prisijungimo duomenys (`admin@g.com` / `admin`) tinka tik demonstracijai ir gamyboje turi būti pakeisti per konfigūraciją (`Seed:*`, `Jwt:Key`).

---

## 5. Paleidimas

Reikalavimai: .NET 10 SDK, PostgreSQL, Node.js (klientui).

1. Sukurti duomenų bazę ir įkelti pavyzdinius duomenis (PowerShell). Dump failas ištrina ir atkuria lenteles, todėl naudoti tik demonstracinei bazei:

   ```powershell
   createdb -U postgres restaurants
   psql -v ON_ERROR_STOP=1 -U postgres -d restaurants -f "DB dump\db dump.txt"
   ```

2. Sukurti konfigūraciją ir nurodyti PostgreSQL slaptažodį:

   ```powershell
   Copy-Item API\appsettings.example.json API\appsettings.json
   ```

3. Paleisti API (`http://localhost:5298`, Swagger UI `/swagger`):

   ```powershell
   dotnet run --project API\RestaurantApi.csproj
   ```

4. Paleisti klientą kūrimo režimu (`http://localhost:5173`):

   ```powershell
   cd Frontend
   npm install
   npm run dev
   ```

   Gamybinis klientas kompiliuojamas `npm run build`, o failai patalpinami į `API/wwwroot`, kad juos aptarnautų pats API.

Demonstraciniai prisijungimai: `admin@g.com` / `admin` (Admin), `anna@g.com` / `anna` ir `john@g.com` / `john` (savininkai), `maria@g.com` / `maria` (User).

API patikrinimui importuoti [`Postman/RestaurantApi.postman_collection.json`](./Postman/RestaurantApi.postman_collection.json) ir paleisti nuosekliai su įjungtu slapukų saugojimu.
