# PSGC province-to-region map (SRS Appendix A)

Research for SRS Appendix A ("Province-to-region map"). The `setup-foundation` change turns the main table below into `Rules/Regions`: a province → region-code dictionary and the region → island-group map. The same list fills the checkout delivery-province dropdown and gives a Brand its region.

Accessed 2026-11-29.

## 1. Summary

- **Edition used:** PSA PSGC Publication Datafile, **3rd Quarter 2026**, publication date **30 September 2026** (Metadata sheet) [1]. This was the latest edition as of the access date. I also checked the 2nd Quarter 2026 edition (30 June 2026) [2]. Its region and province rows are identical to 3Q 2026.
- **How I got the file:** psa.gov.ph sits behind a Cloudflare bot check. Every PSA page and file URL returned HTTP 403 to automated fetches, so I could not download from PSA itself. I used copies of PSA's own `.xlsx` workbooks from two unrelated GitHub projects. Their byte sizes and SHA-256 prefixes match a third project's independent checksum list of the files PSA serves [4] (details under Sources). I read the PSA workbook itself, not anyone's derived data.
- **PSA's own counts (National Summary sheet, as of 30 Sep 2026):** 18 regions, 82 provinces, 149 cities, 1,493 municipalities, 42,010 barangays [1].
- **Entries in the main table: 85.** That is the 82 PSGC provinces, one "Metro Manila" row for NCR (which has no provinces), and two province-level units that belong to no province: City of Isabela (IX) and Special Geographic Area (BARMM). The developer chose to include those two on 2026-11-29 (Section 5, items 2 and 3).
- **Province names** are copied exactly from the PSGC "Name" column, sorted by region (in the Appendix A order) and then by name, ignoring case.

## 2. Main table

PSGC codes are the 10-digit codes from the 3Q 2026 datafile [1]. Metro Manila has no province code because NCR has no provinces, so its row carries NCR's region code, 1300000000.

| Province | Region code | PSGC code (province-level) |
| --- | --- | --- |
| Metro Manila | NCR | 1300000000 |
| Abra | CAR | 1400100000 |
| Apayao | CAR | 1408100000 |
| Benguet | CAR | 1401100000 |
| Ifugao | CAR | 1402700000 |
| Kalinga | CAR | 1403200000 |
| Mountain Province | CAR | 1404400000 |
| Ilocos Norte | I | 0102800000 |
| Ilocos Sur | I | 0102900000 |
| La Union | I | 0103300000 |
| Pangasinan | I | 0105500000 |
| Batanes | II | 0200900000 |
| Cagayan | II | 0201500000 |
| Isabela | II | 0203100000 |
| Nueva Vizcaya | II | 0205000000 |
| Quirino | II | 0205700000 |
| Aurora | III | 0307700000 |
| Bataan | III | 0300800000 |
| Bulacan | III | 0301400000 |
| Nueva Ecija | III | 0304900000 |
| Pampanga | III | 0305400000 |
| Tarlac | III | 0306900000 |
| Zambales | III | 0307100000 |
| Batangas | IV-A | 0401000000 |
| Cavite | IV-A | 0402100000 |
| Laguna | IV-A | 0403400000 |
| Quezon | IV-A | 0405600000 |
| Rizal | IV-A | 0405800000 |
| Marinduque | MIMAROPA | 1704000000 |
| Occidental Mindoro | MIMAROPA | 1705100000 |
| Oriental Mindoro | MIMAROPA | 1705200000 |
| Palawan | MIMAROPA | 1705300000 |
| Romblon | MIMAROPA | 1705900000 |
| Albay | V | 0500500000 |
| Camarines Norte | V | 0501600000 |
| Camarines Sur | V | 0501700000 |
| Catanduanes | V | 0502000000 |
| Masbate | V | 0504100000 |
| Sorsogon | V | 0506200000 |
| Aklan | VI | 0600400000 |
| Antique | VI | 0600600000 |
| Capiz | VI | 0601900000 |
| Guimaras | VI | 0607900000 |
| Iloilo | VI | 0603000000 |
| Bohol | VII | 0701200000 |
| Cebu | VII | 0702200000 |
| Biliran | VIII | 0807800000 |
| Eastern Samar | VIII | 0802600000 |
| Leyte | VIII | 0803700000 |
| Northern Samar | VIII | 0804800000 |
| Samar | VIII | 0806000000 |
| Southern Leyte | VIII | 0806400000 |
| Negros Occidental | NIR | 1804500000 |
| Negros Oriental | NIR | 1804600000 |
| Siquijor | NIR | 1806100000 |
| City of Isabela | IX | 0990100000 |
| Sulu | IX | 0906600000 |
| Zamboanga del Norte | IX | 0907200000 |
| Zamboanga del Sur | IX | 0907300000 |
| Zamboanga Sibugay | IX | 0908300000 |
| Bukidnon | X | 1001300000 |
| Camiguin | X | 1001800000 |
| Lanao del Norte | X | 1003500000 |
| Misamis Occidental | X | 1004200000 |
| Misamis Oriental | X | 1004300000 |
| Davao de Oro | XI | 1108200000 |
| Davao del Norte | XI | 1102300000 |
| Davao del Sur | XI | 1102400000 |
| Davao Occidental | XI | 1108600000 |
| Davao Oriental | XI | 1102500000 |
| Cotabato | XII | 1204700000 |
| Sarangani | XII | 1208000000 |
| South Cotabato | XII | 1206300000 |
| Sultan Kudarat | XII | 1206500000 |
| Agusan del Norte | XIII | 1600200000 |
| Agusan del Sur | XIII | 1600300000 |
| Dinagat Islands | XIII | 1608500000 |
| Surigao del Norte | XIII | 1606700000 |
| Surigao del Sur | XIII | 1606800000 |
| Basilan | BARMM | 1900700000 |
| Lanao del Sur | BARMM | 1903600000 |
| Maguindanao del Norte | BARMM | 1908700000 |
| Maguindanao del Sur | BARMM | 1908800000 |
| Special Geographic Area | BARMM | 1999900000 |
| Tawi-Tawi | BARMM | 1907000000 |

## 3. Count per region

| Region code | Entries |
| --- | --- |
| NCR | 1 |
| CAR | 6 |
| I | 4 |
| II | 5 |
| III | 7 |
| IV-A | 5 |
| MIMAROPA | 5 |
| V | 6 |
| VI | 5 |
| VII | 2 |
| VIII | 6 |
| NIR | 3 |
| IX | 5 |
| X | 5 |
| XI | 5 |
| XII | 4 |
| XIII | 5 |
| BARMM | 6 |
| **Total** | **85** |

Leaving out the three non-province rows (Metro Manila, City of Isabela, Special Geographic Area), these counts match the PROV. column of PSA's National Summary sheet for every region [1], and the total is 82, which equals PSA's national total. PSA lists 0 provinces in NCR, 4 in IX and 5 in BARMM.

## 4. Recent changes verified

| Change | What the PSGC shows (3Q 2026) | Legal basis and effective date |
| --- | --- | --- |
| **Negros Island Region (NIR)** | Region `1800000000` "Negros Island Region (NIR)" holds Negros Occidental (`1804500000`), Negros Oriental (`1804600000`) and Siquijor (`1806100000`). Their old 9-digit correspondence codes (064500000, 074600000, 076100000) show where they came from: Region VI and Region VII [1]. Bacolod City (HUC, `1830200000`) is also in NIR. | RA 12000, "Negros Island Region Act", approved 11 June 2024. Section 3 makes NIR Negros Occidental (including Bacolod City), Negros Oriental and Siquijor. It takes effect 15 days after complete publication (Section 10) [10]. I did not confirm the publication date. |
| **Sulu leaves BARMM, joins Region IX** | Sulu is province `0906600000` under Region IX (Zamboanga Peninsula). Its old correspondence code is 156600000, from the former ARMM region code 15 [1]. Region IX now has 4 provinces, and BARMM has 5. National Summary footnotes say Region IX's population "includ[es] the population count of Sulu" and BARMM's excludes it [1]. Sulu is already in Region IX in the 3Q 2025 edition (as of 30 Sep 2025) [3]. | The Supreme Court decision of 9 Sep 2024 (G.R. No. 242255, consolidated with G.R. Nos. 243246 and 243693) declared RA 11054 "VOID ... in so far as it includes petitioner Province of Sulu" and held that "The Province of Sulu shall not be part of the Bangsamoro Autonomous Region" [8]. The resolution of 26 Nov 2024 denied the motions for reconsideration "with FINALITY" and made the ruling "FINAL AND IMMEDIATELY EXECUTORY" [9]. Executive Order No. 91, s. 2025, dated 30 July 2025, Section 3: "the Province of Sulu is hereby declared a part of Region IX (Zamboanga Peninsula)". It took effect immediately on publication (Section 18) [6]. PSA then announced the transfer and the new code in a release dated 29 Aug 2025 [5] (not fetched directly; see Limits). |
| **Maguindanao split** | Maguindanao del Norte (`1908700000`) and Maguindanao del Sur (`1908800000`) are BARMM provinces. The old "Maguindanao" no longer appears [1]. | RA 11550, approved 27 May 2021. Section 2 divides Maguindanao into "two (2) distinct and independent provinces", and Section 3 lists 12 municipalities for del Norte and 24 for del Sur. Section 48 requires a COMELEC plebiscite [12]. The plebiscite was held on 17 Sep 2022 and ratified the split, which I know only from news reports (see Limits). |
| **Davao de Oro** | Province `1108200000` "Davao de Oro". Its "Old names" column says "Compostela Valley" [1]. | Rename law and plebiscite not checked; the PSGC name is what matters here. |
| **Other old names in the PSGC** | "Samar" (old name "Western Samar") and "Cotabato" (old name "North Cotabato") [1]. | Not checked; use the PSGC names as written. |
| **BARMM Special Geographic Area** | `1999900000` "Special Geographic Area" is a BARMM row with no Geographic Level, so it is not a province. It holds 8 municipalities: Kapalawan, Old Kaabakan, Kadayangan, Nabalawag, Pahamuddin, Malidegao, Ligawasan and Tugunan (`1999901000`–`1999908000`) [1]. | PSA press release on eight new BARMM municipalities, April 2024 [13] (not fetched). No effect on the province list. |
| **Anything else, 2023–2026** | I compared the region and province rows of the 3Q 2025, 2Q 2026 and 3Q 2026 datafiles. They are identical: 18 regions, 82 provinces, plus the City of Isabela and SGA rows [1][2][3]. | According to search-result summaries of PSA's quarterly update pages, the 2026 quarters made only municipality and barangay renamings and name corrections [14] (not fetched). I found no province created by a ratified plebiscite in 2026. Bills for new provinces were reported in March 2026 (Cotabato, Surigao del Sur, Zamboanga del Norte), but none has passed a plebiscite. That comes from a non-primary lead, so I did not verify it. |

## 5. Edge cases and recommendations

Every case is listed here so that nothing gets decided silently. Shipping impact refers to SRS Section 5 zones (₱60 same region, ₱90 same island group, ₱130 different island group).

1. **Metro Manila / NCR, including Pateros.** The PSGC gives NCR no provinces. It lists 16 cities (all HUCs) and one municipality, Pateros (`1381701000`) [1]. **Recommendation:** keep one "Metro Manila" → NCR row, as the SRS says, with no Pateros or city rows. A buyer in Pateros or any Metro Manila city picks "Metro Manila".

2. **City of Isabela (Basilan island, Region IX).** The PSGC lists `0990100000` "City of Isabela (Not a Province)" under Region IX. PSA's Notes sheet says it is "geographically located within the island province of Basilan" but "administratively classified as part of Region IX (Zamboanga Peninsula) and has been assigned a special province code" [1]. It is the only city whose region differs from its geographic province: a buyer or brand there who picks "Basilan" gets BARMM, which is wrong. Both regions are in Mindanao, so the fee error is at most ₱60 versus ₱90 and only occurs when the other side is in IX or BARMM. A brand's derived `Region` would also be wrong (it shows on the QR origin card).
   **Decision (2026-11-29):** the row `City of Isabela` → `IX` (PSGC `0990100000`) is in the main table. It is a single extra row and keeps the brand region correct.

3. **Special Geographic Area (BARMM).** The SGA is a PSGC unit at the same level as a province, with no province (`1999900000`) [1]. Its 8 municipalities sit inside the territory of Cotabato province (Region XII), so a buyer there who picks "Cotabato" gets XII instead of BARMM. The PSGC file does not say this; it is general knowledge I did not verify from a primary source. The fee impact is the same as for Isabela (Mindanao to Mindanao, ₱60 versus ₱90).
   **Decision (2026-11-29):** the row `Special Geographic Area` → `BARMM` (PSGC `1999900000`) is in the main table, for the same reason as Isabela.

4. **Cotabato City (BARMM, not in a province).** It is an independent component city coded `1908703000`, inside Maguindanao del Norte's code block, with old correspondence code 129804000 (Region XII) [1]. RA 11550 does not make it part of either Maguindanao province. It only joins the city to Maguindanao del Norte's legislative district (Section 9) [12]. A buyer there who picks "Maguindanao del Norte" gets BARMM, which is correct.
   **Recommendation:** add no row, because the region already comes out right. The name invites mistakes, though: "Cotabato" (the province, XII) is not Cotabato City (BARMM), and South Cotabato is a third place. Optionally, put this hint near the dropdown: "Cotabato City: pick Maguindanao del Norte."

5. **Highly urbanized and independent component cities.** The PSGC gives HUCs their own codes outside any province (for example, Cebu City `0730600000` is not under Cebu `0702200000`) [1]. I matched each HUC and ICC to its geographic province through the old correspondence code. In every case the city's region equals that province's region [1]. **Recommendation:** add no rows; the buyer picks the surrounding province. The common ones:

   | City | Pick this province | Region |
   | --- | --- | --- |
   | Baguio | Benguet | CAR |
   | Angeles | Pampanga | III |
   | Olongapo | Zambales | III |
   | Lucena | Quezon | IV-A |
   | Puerto Princesa | Palawan | MIMAROPA |
   | Iloilo City | Iloilo | VI |
   | Bacolod | Negros Occidental | NIR |
   | Cebu City, Lapu-Lapu, Mandaue | Cebu | VII |
   | Tacloban | Leyte | VIII |
   | Zamboanga City | Zamboanga del Sur | IX |
   | Cagayan de Oro | Misamis Oriental | X |
   | Iligan | Lanao del Norte | X |
   | Davao City | Davao del Sur | XI |
   | General Santos | South Cotabato | XII |
   | Butuan | Agusan del Norte | XIII |
   | Dagupan, Santiago, Naga, Ormoc (ICCs) | Pangasinan, Isabela, Camarines Sur, Leyte | I, II, V, VIII |

6. **Old and confusable names.** These are Compostela Valley (now Davao de Oro), North Cotabato (now Cotabato), Western Samar (now Samar), and Isabela the province (II) versus the City of Isabela (IX). **Recommendation:** use only the current PSGC names, and let the seed generator reject old names, as ADR-0003 already does for any non-list value.

7. **Datafile quirks, if anyone regenerates from the `.xlsx`.** Some city names carry trailing spaces or footnote marks ("City of Lucenaa/"). BARMM's region name is written "In" in the PSGC sheet but "in" in the National Summary. The "Prov Sum" sheet is stale: it says "As of 30 June 2020" and still shows the old ARMM with Maguindanao and Sulu, and the NIR provinces in VI/VII [1]. Province names in the PSGC sheet are clean. **Recommendation:** use the table above. If you regenerate, take the PSGC sheet's `Prov` rows, trimmed, then add Metro Manila, City of Isabela and Special Geographic Area by hand.

## 6. Limits: what I could and could not verify from a primary source

- **Verified from PSA's own datafile:** every province name, region and PSGC code in the main table, the counts, the City of Isabela note, the SGA, Cotabato City's code, the old names, and Sulu's placement in Region IX with code `0906600000` [1][2]. One caveat: the file came from GitHub copies, not from psa.gov.ph. The 3Q and 2Q 2026 copies match an independent list of PSA-served file sizes and SHA-256 prefixes [4]. The 3Q 2025 copy [3] does **not** match that list. It carries an extra sheet named "Inserted by Fortinet", so a network proxy altered it, and I use it only to back up the claim that Sulu was in Region IX by 30 Sep 2025.
- **Verified from the law or ruling (LawPhil copies):** RA 12000 (date, composition, effectivity clause) [10]; SC decision of 9 Sep 2024 and resolution of 26 Nov 2024 [8][9]; EO 91, s. 2025 (date, Section 3, effectivity) [6]; RA 11550 (date, Sections 2, 3, 9, 48) [12]. The Official Gazette [7] returned 403 and the SC e-library copy did not show up in search, so the LawPhil copies are the only copies I read.
- **Not verified directly (PSA pages blocked by Cloudflare):**
  - the PSA Sulu release and its date of 29 Aug 2025 [5], known only from a search-engine summary;
  - PSA's June 2024 NIR press release [11];
  - the April 2024 SGA press release [13];
  - the 2026 quarterly update pages and the 12 Oct 2026 release date of the 3Q 2026 update [14].
- **Not verified at all:** the publication dates (and so the exact effective dates) of RA 12000 and EO 91; the Maguindanao plebiscite date of 17 Sep 2022 (news only); the claim that the SGA lies within Cotabato province's territory; pending bills for new provinces.
- **Recommended follow-up (one minute, by hand):** open https://psa.gov.ph/classification/psgc in a normal browser, confirm that 3Q 2026 is still the latest edition, and check the downloaded file's SHA-256 against [1].

## 7. Sources

Accessed 2026-11-29 unless noted.

1. Philippine Statistics Authority, *PSGC Publication Datafile, 3rd Quarter 2026* (`PSGC-3Q-2026-Publication-Datafile.xlsx`, publication date 30 Sep 2026), sheets Metadata, National Summary, PSGC, Notes, Prov Sum. Official page: https://psa.gov.ph/classification/psgc (HTTP 403 to automated fetch). Copy read: https://raw.githubusercontent.com/knvillena/go-psgc-parser/HEAD/PSGC-3Q-2026-Publication-Datafile.xlsx. 3,248,857 bytes, SHA-256 `8aad47f84e4f6317dc4222b9fe35d36b5d71f2b74ad8f0c7622289c131dc9a59`.
2. Philippine Statistics Authority, *PSGC Publication Datafile, 2nd Quarter 2026* (publication date 30 Jun 2026). Copy read: https://raw.githubusercontent.com/aivangogh/ph-address/HEAD/assets/PSGC-2Q-2026-Publication-Datafile.xlsx. 3,250,889 bytes, SHA-256 `31892bc2bdde3ea0682562d9412b5bab4d45a0be5e5a5b4f6c9d7714b94bca5d`.
3. Philippine Statistics Authority, *PSGC Publication Datafile, 3rd Quarter 2025* (publication date 30 Sep 2025). Copy read: https://raw.githubusercontent.com/niccoreyes/psgc-reverse-eng/HEAD/older/PSGC-3Q-2025-Publication-Datafile.xlsx. The copy is altered (an extra "Inserted by Fortinet" sheet), and its SHA-256 `4e2960d5…` does not match [4]. Used only as backing evidence.
4. Independent checksum list of PSA-served PSGC datafiles (sizes and SHA-256 prefixes, 3Q 2026 file downloaded 2026-10-24): https://github.com/altcoder/philippines-psgc-shapefiles/issues/94. This is not a primary source; I used it only to check file integrity.
5. PSA, "The Province of Sulu Officially Transferred to Region IX (Zamboanga Peninsula)", 29 Aug 2025: https://psa.gov.ph/content/province-sulu-officially-transferred-region-ix-zamboanga-peninsula (HTTP 403; not read directly).
6. Executive Order No. 91, s. 2025, 30 July 2025 (LawPhil copy): https://lawphil.net/executive/execord/eo2025/eo_91_2025.html
7. Executive Order No. 91, s. 2025, Official Gazette: https://www.officialgazette.gov.ph/2025/07/30/executive-order-no-91-s-2025/ (HTTP 403; not read).
8. Supreme Court En Banc, *Province of Sulu v. Medialdea*, G.R. No. 242255 (with G.R. Nos. 243246 and 243693), Decision, 9 Sep 2024 (LawPhil): https://lawphil.net/judjuris/juri2024/sep2024/gr_242255_2024.html
9. Supreme Court En Banc, same case, Resolution, 26 Nov 2024 (LawPhil): https://lawphil.net/judjuris/juri2024/nov2024/gr_242255_2024.html
10. Republic Act No. 12000, Negros Island Region Act, approved 11 June 2024 (LawPhil): https://lawphil.net/statutes/repacts/ra2024/ra_12000_2024.html
11. PSA, Press Release on the June 2024 PSGC update (NIR): https://psa.gov.ph/system/files/scd/Press-Release-June2024PSGC.pdf (HTTP 403; not read).
12. Republic Act No. 11550, Charter of the Provinces of Maguindanao del Norte and Maguindanao del Sur, approved 27 May 2021 (LawPhil): https://lawphil.net/statutes/repacts/ra2021/ra_11550_2021.html
13. PSA, Press Release on eight new municipalities in BARMM, April 2024: https://psa.gov.ph/system/files/scd/Press-Release-Eight-New-Mun-in-BARMM-April%202024.pdf (HTTP 403; not read).
14. PSA, PSGC quarterly update pages, for example "Second Quarter 2026 PSGC Updates": https://psa.gov.ph/classification/psgc/node/1684083815 and the index https://psa.gov.ph/classification/psgc/index (HTTP 403; known only from search-result summaries).
