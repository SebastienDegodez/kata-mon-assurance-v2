# Kata Assurance Automobile - Object Calisthenics

Ce projet est un exercice de programmation conçu pour pratiquer les règles de l'**Object Calisthenics** (et du Domain-Driven Design tactique) dans un contexte métier riche : l'assurance automobile.

L'objectif est d'implémenter un moteur de règles d'assurance (éligibilité, tarification, franchise) en respectant strictement des principes de design orienté objet forts.

## 🚗 Domaine Métier

Nous simulons une compagnie d'assurance proposant des contrats pour divers types de véhicules :
*   **Voitures** (Thermique / Électrique)
*   **Motos** (Avec gestion fine de la puissance)
*   **Mobilités douces** : Trottinettes électriques, Vélos électriques.

## 📜 Fonctionnalités & Règles à Implémenter

Les règles détaillées sont décrites dans les fichiers Gherkin (`.feature`) situés dans le dossier `features/`.

### 1. Éligibilité (`01_eligibilite.feature`)
*   **Contrôle de l'âge** : Refus des mineurs pour les véhicules lourds (Voiture, Moto), mais autorisation dès 16 ans pour les mobilités douces.
*   **Expérience conductrice** : Les motos très puissantes (> 100 ch) sont interdites aux conducteurs n'ayant pas au moins 5 ans de permis.

### 2. Tarification (`02_tarification.feature`)
*   **Prix socle** : Varie selon le type de véhicule (ex: Voiture 500€ vs Trottinette 100€).
*   **Bonus Écologique** : Réduction de 20% pour tous les véhicules électriques.
*   **Surprime Novice** : Majoration de 50% pour les jeunes permis (< 3 ans d'ancienneté).

### 3. Gestion du Risque & Franchise (`03_gestion_risque.feature`)
*   **Calcul dynamique** : La franchise n'est pas toujours fixe.
*   **Profil Risqué** : Pour les conducteurs malussés, la franchise devient un pourcentage (10%) de la valeur du véhicule.
*   **Protection Mobilité** : Plafonnement de la franchise à 50€ pour vélos et trottinettes.

### 4. Contexte d'Usage (`04_usage_vehicule.feature`)
*   **Stationnement** : Bonus de sécurité pour les véhicules dormant dans un garage fermé.
*   **Usage** : Offre "Petit Rouleur" (-10%) si moins de 8000 km/an.
*   **Exclusions** : Rejet automatique des usages professionnels non couverts (VTC, Livraison).

### 5. Fidélité & Offres Famille (`05_fidelite_famille.feature`)
*   **Multi-contrats** : Si un client a déjà un véhicule assuré, le second bénéficie de 15% de réduction.
*   **Statut Gold** : Un client fidèle (> 5 ans) se voit offrir la franchise "Bris de glace".
*   **Cumul des offres** : Gestion intelligente de l'application successive des réductions (Eco + Multi-contrat).

## 🛠 Défis Techniques : Object Calisthenics

Ce kata est une opportunité d'appliquer les 9 règles de l'Object Calisthenics pour obtenir un code ultra-modulaire et expressif.

Points d'attention suggérés :
*   **Value Objects** : Ne pas utiliser de types primitifs (`int`, `string`) pour des concepts métier. Créez des objets `DriverAge`, `EnginePower`, `Mileage`, `LicenseDuration`.
*   **First Class Collections** : Ne pas manipuler des `List<Contract>` directement, mais créer une classe `ClientPortfolio` pour gérer les opérations sur l'ensemble des contrats (comme la règle du 2ème véhicule).
*   **Tell, Don't Ask** : Éviter les Getters/Setters. Ne demandez pas l'âge d'un conducteur pour décider, demandez au conducteur s'il est éligible ou demandez à un objet `EligibilityRule` de valider le profil.
*   **Encapsulation** : Les règles de calcul (les 20%, les 500€) ne doivent pas traîner dans des `if` au milieu d'un contrôleur, mais être encapsulées dans des objets métier.
