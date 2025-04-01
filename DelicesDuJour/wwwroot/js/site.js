if (document.getElementsByClassName('splide').length > 0) // S'il existe au moins un élément contenant la classe .splide
{
    let splide = new Splide('.splide', { // On initialise un nouveau carrousel Splide ciblant l'élément ayant la classe .splide
        width: '100%', // Le carrousel prend toute la largeur de son conteneur
        start: 1, // Le carrousel démarre sur la deuxième diapositive (les index commencent à 0)
        perPage: 5, // Affiche 5 slides visibles en même temps
        gap: '10px', // Espace de 10 pixels entre chaque slide
        pagination: false, // Les petits points de pagination en bas sont désactivés
        type: 'loop', // Le carrousel tourne en boucle infinie. Arrivé à la fin, il revient au début.
        autoplay: true, // Le carrousel défile automatiquement
        interval: 5500, // intervalle en millisecondes (5.5 secondes) entre chaque slide.
        snap: true, // Le slider "s'accroche" bien à la slide la plus proche à la fin du mouvement 
        1600: {
            perPage: 3 // Configuration responsive : < 1600px → 3 slides visibles < 1000px → 2 slides
            // < 750px → 1 seule slide
        },
        1000: {
            perPage: 2
        },
        750: {
            perPage: 1
        }
    }



    );
    splide.mount();
}




const menuHamburger = document.getElementById("btn_toogle_filters")
const texte_filtre = document.getElementById("filters_nav")

menuHamburger.addEventListener('click', () => {
    texte_filtre.classList.toggle('open')
})

function recherche() {
    // récupération de la valeur de la recherche
    let chaine = document.getElementById("recherche").value;

    // appel du serveur pour récupéré les recettes correspondant à la recherche
    fetch("/recettes/recherche?recherche=" + chaine).then((reponse) => {
        return reponse.json();

    }).then((json) => {
        console.log(json);
        for (let i = 0; i < json.length; i++) {
            afficherRecette(json[i]); // Une fois les données reçues, on les affiche dans la console puis on appelle 
            // la fonction afficherRecette() pour chaque élément du tableau json
        }
    })

}
function afficherRecette(recette) {
    let containeurRecette = document.createElement("div");
    containeurRecette.classList.add("div3ResultatRecherche");
    // On crée dynamiquement un élément <div> pour afficher la recette. Il reçoit une classe CSS "div3ResultatRecherche"

    let titreRecette = document.createElement("h2"); // On crée un élément <h2> avec le nom de la recette, 
    // et on l’ajoute dans la div créée juste avant
    titreRecette.classList.add("TitreRecette");

    titreRecette.textContent = recette.nom;
    containeurRecette.append(titreRecette);
    document.getElementById("recettes").append(containeurRecette);
    // Le conteneur de la recette est injecté dans la page, dans un élément ayant l’ID recettes

    let link = document.createElement('a');
    // On crée un lien qui redirige vers la page de détail de la recette
    link.href = 'detail/' + recette.id;
    let image = document.createElement('img');
    image.classList.add("imgRecherche");
    image.src = recette.photo;
    image.alt = recette.nom;
    // On crée une image avec : src → URL de la photo de la recette, alt → alternative textuelle(utile pour 
    // l’accessibilité et le SEO), et une classe CSS "imgRecherche".

    link.appendChild(image);

    // On ajoute l’image dans le lien, puis le lien dans le conteneur de recette
    containeurRecette.append(link);

}
// appel de la fonction quand on clique sur le bouton
document.getElementById("btnrecherche").addEventListener("click", recherche);





