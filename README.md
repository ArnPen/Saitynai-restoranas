# Galutinė projekto ataskaita: Restoranų katalogas

Restoranų, jų meniu, patiekalų ir atsiliepimų valdymo sistema. Sudaro ASP.NET Core REST API (PostgreSQL) ir React vieno puslapio klientas.

## Turinys

1. [Sprendžiamo uždavinio aprašymas](#1-sprendžiamo-uždavinio-aprašymas)
2. [Sistemos architektūra](#2-sistemos-architektūra)
3. [Naudotojo sąsajos projektas](#3-naudotojo-sąsajos-projektas)
4. [Išvados](#5-išvados)

---

## 1. Sprendžiamo uždavinio aprašymas

### 1.1. Sistemos paskirtis

Projekto tikslas – palengvinti restorano lankytojų patirtį ir supaprastinti restoranų bei jų siūlomų patiekalų pasirinkimo procesą.

Veikimo principas – kuriamą sistemą sudaro dvi pagrindinės dalys: internetinė aplikacija, kuria naudojasi restoranų savininkai, klientai ir administratoriai, bei aplikacijų programavimo sąsaja (REST API), užtikrinanti duomenų apsikeitimą tarp naudotojo sąsajos ir duomenų bazės.

Restorano atstovas, norėdamas valdyti savo įstaigos informaciją, prisiregistruoja prie internetinės aplikacijos, kurioje gali sukurti restorano profilį, pateikti jo informaciją bei nuotrauką. Taip pat jis gali kurti ir redaguoti virtualų meniu, sudaryti patiekalų kategorijas, pridėti patiekalus, jų aprašymus, kainas ir nuotraukas. Nauji restoranai turi būti patvirtinti sistemos administratoriaus prieš jiems tampant viešai matomais.
Klientas gali naršyti patvirtintų restoranų sąrašą, ieškoti restoranų pagal pavadinimą ar adresą, peržiūrėti jų meniu, filtruoti patiekalus pagal kainą bei įvertinimus. Taip pat klientas gali peržiūrėti patiekalų įvertinimus ir kitų lankytojų atsiliepimus bei, prisiregistravęs prie sistemos, pats rašyti atsiliepimus ir vertinti patiekalus.
Sistemos administratorius prižiūri sistemos turinį ir naudotojus. Jis tvirtina arba atmeta naujų restoranų registracijas, gali valdyti restoranų informaciją, šalinti netinkamus atsiliepimus bei naudotojų paskyras.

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

## 2. Sistemos architektūra

### 2.1. Naudojamos technologijos

| Sluoksnis    | Technologija           |
| ------------ | ---------------------- |
| Klientas     | React 19               |
| Serveris     | ASP.NET Core (.NET 10) |
| Duomenų bazė | PostgreSQL (Npgsql)    |

### 2.2. Diegimo (deployment) diagrama

![alt text](assets/image.png)

## 3. Naudotojo sąsajos projektas

### 3.1. Pagrindinis puslapis (`/`)

![alt text](assets/1-home-desktop.svg)

![alt text](assets/image-1.png)

### 3.2. Restorano puslapis (`/restaurants/:id`)

![alt text](assets/2-restaurant-menu-desktop.svg)

![alt text](assets/image-2.png)

### 3.3. Patiekalo puslapis su atsiliepimais (`/restaurants/:rid/categories/:cid/foods/:fid`)

![alt text](assets/3-food-detail-desktop.svg)

![alt text](assets/image-3.png)

## 4. Išvados

**Pasiekti rezultatai**

- Sukurta veikianti dviejų dalių sistema: REST API su 27 operacijomis ir React klientas, apimantys visus 1.3 skyriuje išvardytus funkcinius reikalavimus (F1–F19).
- Atskirtos atsakomybės: valdikliai, paslaugos ir saugyklos. Teisių taisyklės (`Access`) sutelktos vienoje vietoje, todėl jos vienodai taikomos visiems resursams.
- Autentifikacija atlikta saugiau nei įprastas „JWT `localStorage`“ sprendimas: raktai tik `HttpOnly` slapukuose, įdiegta CSRF apsauga ir atnaujinimo raktų rotacija su pakartotinio panaudojimo aptikimu.
- API nuoseklus: vienodas klaidų formatas, vieningas puslapiavimas, HATEOAS tipo `_links`, užklausų keliuose tikrinama visa tėvinių resursų grandinė (neteisinga kombinacija grąžina `404`).
- Sąsaja pritaikyta mobiliesiems ir suprojektuota iš anksto parengtų wireframe.
- API galima greitai patikrinti Postman kolekcija (visos 27 operacijos, klaidų atvejai, savaime išsivalo sukurtus duomenis).

**Žinomi apribojimai ir galimi patobulinimai**

- Duomenų bazė kuriama per `EnsureCreated`, migracijų nėra, todėl schemos keitimas paleistoje sistemoje reikalautų rankinio darbo.
- Nuotraukos saugomos serverio failų sistemoje. Naudojant kelis serverio egzempliorius, reikėtų bendros saugyklos (pvz., objektų saugyklos).
- Automatiniai testai aprėpia tik API per Postman ir klientinę puslapiavimo logiką. Verslo logikos vienetinių testų ir kliento komponentų testų nėra.
- Nėra apribojimo prisijungimo bandymų skaičiui (rate limiting).
- Atsiliepimai neredaguojami (galima tik ištrinti ir parašyti iš naujo).
- Nėra el. pašto patvirtinimo ir slaptažodžio atkūrimo.
- Numatyti pavyzdiniai administratoriaus prisijungimo duomenys (`admin@g.com` / `admin`) tinka tik demonstracijai ir gamyboje turi būti pakeisti per konfigūraciją (`Seed:*`, `Jwt:Key`).
