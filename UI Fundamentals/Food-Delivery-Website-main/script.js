window.onscroll = () =>{
    if (window.scrollY > 60) {
        document.querySelector('#scroll-top').classList.add('active');
        
    } else {
        document.querySelector('#scroll-top').classList.remove('active');
    }
}
function loader() {
    document.querySelector('.loader-container').classList.add('fade-out');
}

function fadeOut() {
    setTimeout(loader, 3000); // run only once after 3 seconds
}

window.onload = fadeOut;

// ******************************************************************************************
// Login / Signup
//  *****************************************************************************************

// Utility function to show Bootstrap alert
function showAlert(message, type = 'success', timeout = 3000) {
    const alertId = 'alert-' + Date.now();
    const alertHtml = `
        <div id="${alertId}" class="alert alert-${type} alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;
    $('#alertContainer').append(alertHtml);
    setTimeout(() => {
        $('#' + alertId).alert('close');
    }, timeout);
}

// Login AJAX
$('#login form').submit(function(e) {
    e.preventDefault();
    $.ajax({
        type: 'POST',
        url: 'http://localhost:5052/Auth/Login',
        data: {
            email: $('#login input[type="text"]').val(),
            password: $('#login input[type="password"]').val()
        },
        success: function(response) {
            $('#authModal').modal('hide'); // hide modal
            showAlert(response.message, 'success');
            
            // Update navbar
            $('#authButtons').hide();
            $('#usernameDisplay').show();
            $('#usernameDisplay span').text('Hello, ' + response.fullName); 
        },
        error: function(xhr) {
            const msg = xhr.responseJSON && xhr.responseJSON.message ? xhr.responseJSON.message : "An unexpected error occurred";
            showAlert(msg, 'danger');
        }
    });
});

// Signup AJAX
$('#signup form').submit(function(e) {
    e.preventDefault();
    $.ajax({
        type: 'POST',
        url: 'http://localhost:5052/Auth/Signup',
        data: {
            FullName: $('#signup input[type="text"]').val(),
            Email: $('#signup input[type="email"]').val(),
            Password: $('#signup input[type="password"]:first').val()
        },
        success: function(response) {
            $('#authModal').modal('hide');
            showAlert(response.message, 'success');

            // Update navbar
            $('#authButtons').hide();
            $('#usernameDisplay').show();
            $('#usernameDisplay span').text('Hello, ' ); 
        },
        error: function(xhr) {
            const msg = xhr.responseJSON && xhr.responseJSON.message ? xhr.responseJSON.message : "An unexpected error occurred";
            showAlert(msg, 'danger');
        }
    });
});

// Reset forms when modal fully hides
$('#authModal').on('hidden.bs.modal', function () {
    $('#login form')[0].reset();
    $('#signup form')[0].reset();
});

// Logout button
$('#logoutBtn').click(function() {
    showAlert('Logging out...', 'info');
    // Reset navbar
    $('#usernameDisplay').hide();
    $('#authButtons').show();
    // Optional: clear local storage or cookies if used for auth
});

// ******************************************************************************************
// OUR'S SPECIAL
//  *****************************************************************************************

    // const specials = [
    //     {
    //         image: "images/s-img-1.jpg",
    //         icon: "images/s-1.png",
    //         title: "tasty burger",
    //         description: "in our Tasty Burger, a perfect blend of succulent, premium beef, fresh, crisp vegetables, and our signature sauce, all nestled in a perfectly toasted bun. Each bite promises a burst of mouthwatering flavors that will leave you craving more. Experience burger perfection today!"
    //     },
    //     {
    //         image: "images/s-img-2.jpg",
    //         icon: "images/s-2.png",
    //         title: "tasty pizza",
    //         description: "Savor our Tasty Pizza, crafted with a crispy, golden crust, rich tomato sauce, and the finest, freshest toppings. Melted cheese and a perfect blend of herbs make every slice a delightful experience. Enjoy a slice of pizza perfection!"
    //     },
    //     {
    //         image: "images/s-img-3.jpg",
    //         icon: "images/s-3.png",
    //         title: "cold ice-cream",
    //         description: "Treat yourself to our Cold Ice Cream, a creamy, dreamy delight that melts in your mouth. Choose from a variety of rich, indulgent flavors, each crafted to perfection. Refreshingly cool and irresistibly smooth, it's the perfect treat for any time of day."
    //     },
    //     {
    //         image: "images/s-img-4.jpg",
    //         icon: "images/s-4.png",
    //         title: "cold drinks",
    //         description: "Quench your thirst with our Cold Drinks, a refreshing selection of beverages that offer a burst of cool, invigorating flavors. Whether you prefer classic sodas, sparkling waters, or fruity refreshments, each sip is a delightful way to stay cool and refreshed. Enjoy the chill!"
    //     },
    //     {
    //         image: "images/s-img-5.jpg",
    //         icon: "images/s-5.png",
    //         title: "tasty sweets",
    //         description: "Delight in our Tasty Sweets, a heavenly assortment of desserts crafted to satisfy your sweet tooth. From decadent cakes and pastries to creamy puddings and confections, each treat is made with the finest ingredients for an indulgent experience. Enjoy the sweetness in every bite!"
    //     },
    //     {
    //         image: "images/s-img-6.jpg",
    //         icon: "images/s-6.png",
    //         title: "tasty breakfast",
    //         description: "Start your day right with our Tasty Breakfast, featuring a delicious array of morning favorites. From fluffy pancakes and golden waffles to hearty omelets and fresh fruit bowls, every dish is made to energize and satisfy. Enjoy a breakfast that's both delicious and nourishing!"
    //     }
    // ];

    let specials = []; // global variable

    // Fetch the data and store in specials
    $.ajax({
        url: "http://localhost:5052/Specials", // your API endpoint
        method: "GET",
        async: false, // blocks until data is fetched (so specials is filled before using)
        success: function(data) {
            specials = data; // store globally
        },
        error: function(err) {
            console.error("Failed to fetch specials:", err);
        }
    });

      // Select the container scoped inside #speciality
    const specialityContainer = $('#speciality .box-container');

    // Loop through the array and append each box
    specials.forEach(item => {
        const box = `
            <div class="box">
                <img class="image" src="${item.image}" alt="">
                <div class="content">
                    <img src="${item.icon}" alt="">
                    <h3>${item.title}</h3>
                    <p><span>${item.description}</span></p>
                </div>
            </div>
        `;
        specialityContainer.append(box);
    });

// ******************************************************************************************
// OUR'S POPULAR
//  *****************************************************************************************

// const popularItems = [
//         { price: "₹150 - ₹450", image: "images/p-1.jpg", alt: "burger", title: "tasty burger" },
//         { price: "₹500 - ₹2100", image: "images/p-2.jpg", alt: "cakes", title: "tasty cakes" },
//         { price: "₹50 - ₹400", image: "images/p-3.jpg", alt: "sweets", title: "tasty sweets" },
//         { price: "₹30 - ₹600", image: "images/p-4.jpg", alt: "cupcakes", title: "tasty cupcakes" },
//         { price: "₹40 - ₹120", image: "images/p-5.jpg", alt: "drinks", title: "cold drinks" },
//         { price: "₹35 - ₹380", image: "images/p-6.jpg", alt: "ice-cream", title: "tasty ice-creams" }
//     ];

    let popularItems = []; // global variable

    // Fetch the data and store in PopularItems
    $.ajax({
        url: "http://localhost:5052/PopularItems", // your API endpoint
        method: "GET",
        async: false, // blocks until data is fetched (so specials is filled before using)
        success: function(data) {
            popularItems = data; // store globally
        },
        error: function(err) {
            console.error("Failed to fetch popularItems:", err);
        }
    });

    // Select the container scoped inside #popular
    const popularContainer = $('#popular .box-container');

    // Loop through the array and append each box
    popularItems.forEach(item => {
        const box = `
            <div class="box">
                <span class="price"> ${item.price} </span>
                <img src="${item.image}" alt="${item.alt}">
                <h3>${item.title}</h3>
                <div class="stars">
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                    <i class="fas fa-star"></i>
                </div>  
            </div>
        `;
        popularContainer.append(box);
    });

// ******************************************************************************************
// Gallery
//  *****************************************************************************************

// const galleryItems = [
//         {
//             image: "images/g-1.jpg",
//             title: "Tasty Burger",
//             description: "Absolutely delicious! The Tasty Burger was juicy and flavorful, easily the best burger I've had in a long time."
//         },
//         {
//             image: "images/g-3.jpg",
//             title: "tasty food",
//             description: "Breakfast here is amazing! The pancakes were fluffy, and the omelet was packed with fresh ingredients. A great way to start the day!"
//         },
//         {
//             image: "images/g-4.jpg",
//             title: "TastyBites",
//             description: "The cupcakes from TastyBites are absolutely delightful! They're moist, flavorful, and beautifully decorated. Each bite is a little piece of heaven. I can't resist ordering them for every special occasion!"
//         },
//         {
//             image: "images/g-5.jpg",
//             title: "Tasty Sweets",
//             description: "The Tasty Sweets are simply divine. Every bite of the cake was moist and delicious. A real treat!"
//         },
//         {
//             image: "images/p-5.jpg",
//             title: "Cold Drinks",
//             description: "The Cold Drinks are so refreshing and full of flavor. They were the perfect complement to my meal."
//         },
//         {
//             image: "images/g-8.jpg",
//             title: "Tasty chocolate",
//             description: "Tasty chocolate from TastyBites are simply delicious! They never fail to satisfy my sweet cravings. Perfect for indulging or sharing with friends."
//         },
//         {
//             image: "images/p-6.jpg",
//             title: "tasty Cold Ice Cream",
//             description: "Cold Ice Cream from TastyBites is a real treat! Creamy, smooth, and oh-so-satisfying. Whether you're cooling off on a hot day or just need a sweet pick-me-up, their ice cream hits the spot every time. Definitely a must-try!"
//         },
//     ];

let galleryItems = []; // global variable

    // Fetch the data and store in galleryItems
    $.ajax({
        url: "http://localhost:5052/Gallery", // your API endpoint
        method: "GET",
        async: false, // blocks until data is fetched (so specials is filled before using)
        success: function(data) {
            galleryItems = data; // store globally
        },
        error: function(err) {
            console.error("Failed to fetch galleryItems:", err);
        }
    });
    // Select the container scoped inside #gallery
    const galleryContainer = $('#gallery .box-container');

    // Loop through the array and append each box
    galleryItems.forEach(item => {
        const box = `
            <div class="box">
                <img src="${item.image}" alt="">
                <div class="content">
                    <h3>${item.title}</h3>
                    <p>${item.description}</p>
                    <a href="/#order" class="btn">order now</a>
                </div>
            </div>
        `;
        galleryContainer.append(box);
    });

    
$('#gallery .box-container .box .content p').each(function() {
    console.log($(this).text());
});


// ******************************************************************************************
// Reviews
//  *****************************************************************************************

// const reviews = [
//         {
//             image: "images/pic1.png",
//             name: "Priya Patel",
//             stars: 4,
//             text: "The Tasty Sweets are simply divine. Every bite of the cake was moist and delicious. A real treat!"
//         },
//         {
//             image: "images/pic2.webp",
//             name: "Rahul Gupta",
//             stars: 4,
//             text: "TastyBites breakfast is truly satisfying! They always hit the spot for me."
//         },
//         {
//             image: "images/pic3.jpg",
//             name: "meera pandi",
//             stars: 4,
//             text: "It's the ultimate comfort food to start your day with. Highly recommend!"
//         },
//     ];

    let reviews = []; // global variable

    // Fetch the data and store in reviews
    $.ajax({
        url: "http://localhost:5052/Reviews", // your API endpoint
        method: "GET",
        async: false, // blocks until data is fetched (so specials is filled before using)
        success: function(data) {
            reviews = data; // store globally
        },
        error: function(err) {
            console.error("Failed to fetch reviews:", err);
        }
    });

    // Select the container scoped inside #review
    const reviewContainer = $('#review .box-container');

    // Loop through the array and append each box
    reviews.forEach(item => {
        let starIcons = '';
        for(let i=0; i<5; i++){
            if(i < item.stars){
                starIcons += '<i class="fas fa-star"></i>';
            } else {
                starIcons += '<i class="far fa-star"></i>';
            }
        }

        const box = `
            <div class="box">
                <img src="${item.image}" alt="">
                <h3>${item.name}</h3>
                <div class="stars">
                    ${starIcons}
                </div>
                <p>${item.text}</p>
            </div>
        `;
        reviewContainer.append(box);
    });


// ******************************************************************************************
// Placing Order
//  *****************************************************************************************

$(document).ready(function () {
    // Fetch gallery items from API to populate dropdown
    $.get("http://localhost:5052/gallery", function (data) {
        data.forEach(function (item) {
            $("#foodDropdown").append(
                $("<option></option>").val(item.title).text(item.title)
            );
        });
    });

    // Handle order submission
    $("#orderForm").on("submit", function (e) {
        e.preventDefault();

        var order = {
            name: $("input[name='customerName']").val(),
            email: $("input[name='email']").val(),
            phoneNumber: $("input[name='phone']").val(),
            foodName: $("select[name='foodName']").val(),
            address: $("textarea[name='address']").val()
        };

        $.ajax({
            url: "http://localhost:5052/api/orders",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(order),
            success: function () {
                alert("Order placed successfully!");
                $("#orderForm")[0].reset();
            },
            error: function (xhr) {
                alert("Failed to place order: " + xhr.responseText);
            }
        });
    });
});

