namespace GestionLaboratoire;

public partial class FormConnexion : Form
{
    // Nombre d'essais ratés (pour bloquer après 5 erreurs)
    private int nbEssais = 0;

    public FormConnexion()
    {
        InitializeComponent();
        AjouterBoutonInscription();
    }

    // Ajoute le bouton "Créer un nouveau compte" sous les boutons existants
    private void AjouterBoutonInscription()
    {
        int largeur = btnQuitter.Right > btnConnexion.Left
            ? btnQuitter.Right - btnConnexion.Left
            : btnConnexion.Width;
        int positionY = Math.Max(btnConnexion.Bottom, btnQuitter.Bottom) + 12;

        Button btnCreerCompte = new Button
        {
            Name = "btnCreerCompte",
            Text = "Créer un nouveau compte",
            BackColor = Color.FromArgb(15, 118, 110),
            ForeColor = Color.White,
            Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Location = new Point(btnConnexion.Left, positionY),
            Size = new Size(largeur, 36),
            UseVisualStyleBackColor = false
        };
        btnCreerCompte.FlatAppearance.BorderSize = 0;
        btnCreerCompte.Click += btnCreerCompte_Click;

        Controls.Add(btnCreerCompte);

        if (ClientSize.Height < btnCreerCompte.Bottom + 20)
        {
            ClientSize = new Size(ClientSize.Width, btnCreerCompte.Bottom + 20);
        }
    }

    private void FormConnexion_Load(object sender, EventArgs e)
    {
        txtLogin.Focus();
    }

    // Ouvre la fenêtre de création de compte et pré-remplit le login créé
    private void btnCreerCompte_Click(object? sender, EventArgs e)
    {
        using var f = new FormInscription();
        if (f.ShowDialog() == DialogResult.OK)
        {
            txtLogin.Text = f.LoginCree;
            txtMotDePasse.Clear();
            txtMotDePasse.Focus();
        }
    }

    // Bouton "Se connecter" (aussi déclenché par la touche Entrée : AcceptButton)
    private void btnConnexion_Click(object sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string motDePasse = txtMotDePasse.Text;

        // 1) Vérifier que les champs ne sont pas vides
        if (login == "" || motDePasse == "")
        {
            MessageBox.Show("Veuillez saisir votre identifiant et votre mot de passe.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();

            // 2) Chercher l'utilisateur par son login
            Utilisateur? utilisateur = db.Utilisateurs.FirstOrDefault(u => u.login == login);

            // 3) Vérifier le mot de passe avec la méthode de la classe Utilisateur
            if (utilisateur != null && utilisateur.sAuthentifier(login, motDePasse))
            {
                // Connexion réussie : on mémorise l'utilisateur et on ferme la fenêtre
                SessionUtilisateur.Courant = utilisateur;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                nbEssais++;
                if (nbEssais >= 5)
                {
                    MessageBox.Show("Trop de tentatives échouées. L'application va se fermer.",
                        "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                MessageBox.Show($"Identifiant ou mot de passe incorrect. (essai {nbEssais}/5)",
                    "Échec de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMotDePasse.Clear();
                txtMotDePasse.Focus();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la connexion : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Bouton "Quitter" (aussi déclenché par la touche Échap : CancelButton)
    private void btnQuitter_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // Case "Afficher le mot de passe"
    private void chkAfficher_CheckedChanged(object sender, EventArgs e)
    {
        txtMotDePasse.UseSystemPasswordChar = !chkAfficher.Checked;
    }
}