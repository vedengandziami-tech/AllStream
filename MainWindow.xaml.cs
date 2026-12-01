using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AllStream
{
    public partial class MainWindow : Window
    {
        // Variable pour savoir si l'utilisateur est sur le formulaire d'inscription (true) ou de connexion (false)
        private bool estModeInscription = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Permet de basculer entre l'affichage "Connexion" et "Inscription"
        private void BtnBasculerMode_Click(object sender, MouseButtonEventArgs e)
        {
            estModeInscription = !estModeInscription;
            LblMessage.Text = ""; // Efface les anciens messages d'erreur

            if (estModeInscription)
            {
                // Affiche les champs supplémentaires (Nom et Préférence)
                PanelInscription.Visibility = Visibility.Visible;
                SousTitreFormulaire.Text = "Créez votre compte pour commencer à regarder";
                BtnAction.Content = "S'inscrire";
                LblQuestionCompte.Text = "Déjà inscrit ? ";
                BtnBasculerMode.Text = "Se connecter";
            }
            else
            {
                // Masque les champs d'inscription
                PanelInscription.Visibility = Visibility.Collapsed;
                SousTitreFormulaire.Text = "Connectez-vous à votre compte";
                BtnAction.Content = "Se connecter";
                LblQuestionCompte.Text = "Nouveau sur AllStream ? ";
                BtnBasculerMode.Text = "Créer un compte";
            }
        }

        // Action déclenchée lors du clic sur le bouton principal ("Se connecter" ou "S'inscrire")
        private void BtnAction_Click(object sender, RoutedEventArgs e)
        {
            string email = TxtEmail.Text.Trim();
            string motDePasse = TxtMotDePasse.Password;

            // 1. Si on est en mode INSCRIPTION, on valide le Nom et la Préférence
            if (estModeInscription)
            {
                string nom = TxtNom.Text.Trim();

                if (!EstNomValide(nom))
                {
                    AfficherErreur("Nom invalide : utilisez uniquement des lettres, espaces ou tirets (min. 2 caractères).");
                    return;
                }

                if (CmbPreference.SelectedIndex <= 0)
                {
                    AfficherErreur("Veuillez sélectionner une préférence (Animé, Film ou Série).");
                    return;
                }
            }

            // 2. Validation de l'Email (commun aux deux modes)
            if (!EstEmailValide(email))
            {
                AfficherErreur("Email invalide : vérifiez le format et l'extension de domaine (ex: .fr, .cg, .com, .co).");
                return;
            }

            // 3. Validation du Mot de passe
            if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 6)
            {
                AfficherErreur("Le mot de passe doit contenir au moins 6 caractères.");
                return;
            }

            // 4. Si toutes les validations réussissent :
            if (estModeInscription)
            {
                string nom = TxtNom.Text.Trim();
                string preference = ((ComboBoxItem)CmbPreference.SelectedItem).Content.ToString()!;
                AfficherSucces($"Bienvenue {nom} ! Inscription réussie (Préférence : {preference}).");

                // Ici, tu pourras ajouter ton code d'enregistrement en base de données
            }
            else
            {
                AfficherSucces("Connexion réussie ! Redirection vers le catalogue AllStream...");

                // Ici, tu pourras vérifier les identifiants en base de données et ouvrir la fenêtre principale
            }
        }

        // Vérifie que le nom ne contient que des lettres (avec accents), espaces, tirets ou apostrophes
        private bool EstNomValide(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                return false;

            // ^ et $ imposent que toute la chaîne corresponde au modèle (entre 2 et 50 caractères)
            string motifNom = @"^[a-zA-ZÀ-ÿ\s'-]{2,50}$";
            return Regex.IsMatch(nom, motifNom);
        }

        // Vérifie que l'email possède un nom de domaine et une extension alphabétique valide (.fr, .cg, .co, .com, etc.)
        private bool EstEmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Explication du Regex :
            // ^[a-zA-Z0-9._%+-]+  -> Identifiant avant le @ (lettres, chiffres, points, tirets)
            // @                   -> Symbole @ obligatoire
            // [a-zA-Z0-9.-]+      -> Nom du domaine (ex: gmail, yahoo, mon-site)
            // \.                  -> Point obligatoire avant l'extension
            // [a-zA-Z]{2,10}$     -> Extension composée UNIQUEMENT de lettres (2 à 10 lettres : .fr, .cg, .co, .com, .org...)
            //                        Tout chiffre ou caractère spécial dans l'extension (ex: .c0m, .fr1, .@) est rejeté.
            string motifEmail = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$";
            return Regex.IsMatch(email, motifEmail);
        }

        // Affiche un message d'erreur en rouge
        private void AfficherErreur(string message)
        {
            LblMessage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4D4D"));
            LblMessage.Text = message;
        }

        // Affiche un message de validation en vert
        private void AfficherSucces(string message)
        {
            LblMessage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ECC71"));
            LblMessage.Text = message;
        }
    }
}