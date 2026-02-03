# Instructions Copilot - Mon Assurance v2

## Architecture et Principes

### Object Calisthenics
Ce projet suit les règles Object Calisthenics :
1. **Un seul niveau d'indentation par méthode**
2. **Ne pas utiliser le mot-clé `else`**
3. **Encapsuler les primitives** - Pas d'int, string, bool nus. Toujours dans des Value Objects.
4. **Collections de première classe** - Une collection = une classe dédiée
5. **Un point par ligne** - Éviter les chaînes d'appels
6. **Ne pas abréger** - Noms explicites et complets
7. **Garder les entités petites** - Maximum 2 variables d'instance
8. **Pas de classes avec plus de 50 lignes**
9. **Pas de getters/setters** - Uniquement des méthodes métier

### Organisation du Code
- **1 fichier = 1 type** (classe, interface, record)
- Namespace : `MonAssurance.<Couche>.<Domaine>`
- Types `sealed` par défaut
- **Value Objects en records C#** avec propriétés privées
- **Pas de factory methods si pas de validation** - Constructeur public direct
- **Architecture en couches** :
  - `MonAssurance.Domain` - Value Objects, Entities, Domain Models
  - `MonAssurance.Application` - Use Cases, Application Services, Règles métier
  - `MonAssurance.Infrastructure` - Repositories, External Services
  - `MonAssurance.Api` - Controllers, Endpoints, DTOs
- **Suffixes des Services** :
  - `DomainService` pour les services du domaine
  - `ApplicationService` pour les services applicatifs
  - Exemple : `EligibiliteApplicationService`, `TarificationDomainService`
- **Code NAIF** - Ne jamais inventer de méthodes ou fonctionnalités non demandées
  - Pas de validation si non requise dans les specs
  - Pas de méthodes "au cas où" ou "par anticipation"
  - Uniquement ce qui est strictement nécessaire pour les scénarios .feature
  - Supprimer toute méthode inutilisée immédiatement

### Structure des Value Objects
```csharp
// Value Object simple - record avec propriété privée
public sealed record Age
{
    private int Valeur { get; init; }

    public Age(int valeur)
    {
        Valeur = valeur;
    }

    public bool EstAuMoins(Age ageMinimum)
    {
        return Valeur >= ageMinimum.Valeur;
    }
}

// Si validation nécessaire - constructeur privé + factory
public sealed record Email
{
    private string Valeur { get; init; }

    private Email(string valeur)
    {
        Valeur = valeur;
    }

    public static Email Creer(string valeur)
    {
        if (!valeur.Contains("@"))
        {
            throw new ArgumentException("Email invalide");
        }
        return new Email(valeur);
    }
}
```

### Règles Métier
- **Les règles vivent dans les objets concernés**
  - Exemple : `TypeVehicule.AgeMinimumRequis()` plutôt que dans une règle externe
- **Tell, Don't Ask** - Demander à l'objet de faire, pas extraire ses données
- Les classes `Regle*` ne font qu'orchestrer, pas implémenter la logique
- **Early returns** pour éviter l'indentation et respecter la règle #1

### Tests
- Utiliser Gherkin (Cucumber) pour les scénarios métier
- Fichiers `.feature` dans `/features`
- Tests unitaires en C# avec xUnit ou NUnit

## Conventions de Nommage

### C#
- Classes : `PascalCase`
- Méthodes : `PascalCase` avec verbes français (`Creer`, `Verifier`, `Obtenir`)
- Variables privées : `_camelCase` avec underscore
- Pas de suffixes `Manager`, `Helper`, `Util`

### Commits
- Format : `type: description`
- Types : `feat`, `fix`, `refactor`, `test`, `chore`, `docs`
- Toujours avec `git commit -s` (signed-off-by)

## Exemples de Code

### Mauvais ❌
```csharp
public class User
{
    public int Age { get; set; }
    public string Type { get; set; }
    
    public bool IsEligible()
    {
        if (Type == "Voiture")
        {
            if (Age >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }
}
```

### Bon ✅
```csharp
// Value Object en record avec propriété privée
public sealed record Age
{
    private int Valeur { get; init; }
    
    public Age(int valeur)
    {
        Valeur = valeur;
    }
    
    public bool EstAuMoins(Age ageMinimum)
    {
        return Valeur >= ageMinimum.Valeur;
    }
}

// Entité avec composition de Value Objects
public sealed record Conducteur(Age Age, AnneesDansPermis AnneesDePermis);

// Règle métier dans l'objet concerné
public sealed record TypeVehicule
{
    private string Valeur { get; init; }
    
    public Age AgeMinimumRequis()
    {
        if (Valeur == "Voiture" || Valeur == "Moto")
        {
            return new Age(18);
        }
        
        return new Age(16);
    }
}

// Early returns pour éviter l'indentation
public sealed class RegleExperience
{
    public Resultat Verifier(Conducteur conducteur)
    {
        if (!conducteur.AnneesDePermis.EstAuMoins(5))
        {
            return Resultat.Refuse();
        }
        
        return Resultat.Accepte();
    }
}
```

## Interdictions

❌ **Ne jamais faire :**
- Getters/Setters automatiques (`{ get; set; }`)
- Primitives nues (int, string, bool) dans les signatures
- Classes nommées `*Manager`, `*Helper`, `*Util`
- Plus de 2 variables d'instance par classe
- Indentation > 1 niveau
- Mot-clé `else`
- Méthodes > 10 lignes
- Classes > 50 lignes
- **Inventer du code non demandé** - Pas de validation, logging, ou features "par anticipation"
- Méthodes privées inutilisées ou qui n'apportent rien (rester naif et direct)

## Workflow de Développement

1. Lire le fichier `.feature` pour comprendre les règles métier
2. Identifier les concepts métier → Value Objects
3. Créer les entités avec max 2 variables
4. Placer la logique métier dans les objets concernés
5. Les règles orchestrent, ne calculent pas
6. Commit avec `-s` et message conventionnel
