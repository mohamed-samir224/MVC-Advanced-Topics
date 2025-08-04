// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//var SearchInp = document.getElementsById("SearchInp");
//SearchInp.addEventListener("keyup  ", function () {

//    var SearchValue = SearchInp.SearchValue;

//    var xhr = new XMLHttpRequest();

//    xhr.open("GET", `https://localhost:7136/Employee/Index?Search=${SearchValue}`)

//    xhr.send();

//    xhr.onreadystatechange = function () {
//        if (xhr.readyState = XMLHttpRequest.DONE) {
//            if (xhr.status == 200) {
//                document.getElementById("SearchInp").innerHTML = xhr.responseText;
//            }
//            else {
//                alert("Something other than 200 was turned");

//            }


//        };



//    };
//}
//);



let element = document.querySelector('Sid');

function anyname () {
    let searchvalue = element.value;
    let xhr = new XMLHttpRequest();
    let url = `https://localhost:7136/employee/index?search=${searchvalue}`;
    xhr.open("Get", url, true);
    xhr.send();
    xhr.onreadystatechange = function () {
        if (xhr.readystate === XMLHttpRequest.done) {
            if (xhr.status === 200) {
                document.querySelector("Input[name='Search']").innerhtml = xhr.responseText;
            } else {
                alert("something other than 200 was returned");
            }
        }
    };
}

element.addEventListener('onkeyup', anyname)

//document.addEventListener('DOMContentLoaded', function () {
//    const searchInput = document.getElementById("id");
//    const resultsContainer = document.getElementById("Search");

//    if (!searchInput || !resultsContainer) return;

//    searchInput.addEventListener("keyup", async function () {
//        const searchValue = this.value.trim();

//        if (searchValue.length >= 2) {
//            try {
//                const response = await fetch(`/Employee/Index?Search=${encodeURIComponent(searchValue)}`);
//                if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
//                resultsContainer.innerHTML = await response.text();
//            } catch (error) {
//                console.error('Fetch error:', error);
//                resultsContainer.innerHTML = `<div class="error">${error.message}</div>`;
//            }
//        } else {
//            resultsContainer.innerHTML = '';
//        }
//    });
//});






// Wait for DOM to load first
//document.addEventListener('DOMContentLoaded', function () {
//    // 1. Get the input element - add null check
//    let searchInput = document.getElementById("id");
//    if (!searchInput) {
//        console.error("Search input element not found!");
//        return;
//    }

//    // 2. Get the results container - add null check
//    let resultsContainer = document.getElementById("Search");
//    if (!resultsContainer) {
//        console.error("Results container element not found!");
//        return;
//    }

//    searchInput.addEventListener("keyup", function () {
//        let searchValue = this.value.trim();

//        // Only search if there's at least 2 characters
//        if (searchValue.length >= 2) {
//            let xhr = new XMLHttpRequest();
//            let url = `https://localhost:7136/Employee/Index?Search=${encodeURIComponent(searchValue)}`;

//            xhr.open("GET", url, true);
//            xhr.send();

//            xhr.onreadystatechange = function () {
//                if (xhr.readyState == XMLHttpRequest.DONE) {
//                    // 3. Verify container still exists before updating
//                    if (!document.getElementById("Search")) {
//                        console.error("Results container disappeared!");
//                        return;
//                    }

//                    if (xhr.status == 200) {
//                        document.getElementById("Search").innerHTML = xhr.responseText;
//                    } else {
//                        // 4. Better error handling
//                        console.error(`Request failed with status ${xhr.status}`);
//                        document.getElementById("Search").innerHTML = `
//                            <div class="error">Error loading results (Status ${xhr.status})</div>
//                        `;
//                    }
//                }
//            };
//        } else {
//            // Clear results if search term is too short
//            resultsContainer.innerHTML = '';
//        }
//    });
//});








