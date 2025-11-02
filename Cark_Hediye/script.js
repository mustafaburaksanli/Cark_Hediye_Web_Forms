const wheel = document.getElementById("wheel");
const spinBtn = document.getElementById("spin-btn");
const finalValue = document.getElementById("final-value");

const rotationValues = [
    { minDegree: 0, maxDegree: 30, value: "%10 indirim" },
    { minDegree: 31, maxDegree: 90, value: "1 ay vip destek" },
    { minDegree: 91, maxDegree: 150, value: "%15 indirim" },
    { minDegree: 151, maxDegree: 210, value: "3 ay ek süre" },
    { minDegree: 211, maxDegree: 270, value: "%5 indirim" },
    { minDegree: 271, maxDegree: 330, value: "1 ay ek süre" },
    { minDegree: 331, maxDegree: 360, value: "%10 indirim" }
];

const data = [16, 16, 16, 16, 16, 16];
const pieColors = ["#8b35bc", "#b163da", "#8b35bc", "#b163da", "#8b35bc", "#b163da"];

let myChart = new Chart(wheel, {
    plugins: [ChartDataLabels],
    type: "pie",
    data: {
        labels: ["1 ay vip destek", "%10 indirim", "1 ay ek süre", "%5 indirim", "3 ay ek süre", "%15 indirim"],
        datasets: [{ backgroundColor: pieColors, data: data }],
    },
    options: {
        responsive: true,
        animation: { duration: 0 },
        plugins: {
            tooltip: false,
            legend: { display: false },
            datalabels: { color: "#ffffff", formatter: (_, context) => context.chart.data.labels[context.dataIndex], font: { size: 14 } },
        },
    },
});

let selectedReward = null;

const valueGenerator = (angleValue) => {
    for (let i of rotationValues) {
        if (angleValue >= i.minDegree && angleValue <= i.maxDegree) {
            selectedReward = i.value;
            finalValue.innerHTML = `<p>Ödülünüz: ${selectedReward}</p> <a href="javascript:void(0);" onclick="redirectToForm()">Ödülün Tanımlanması için buraya tıklayarak formu doldurunuz.</a>`;
            spinBtn.disabled = true;
            break;
        }
    }
    return selectedReward;
};

const redirectToForm = () => {
    if (selectedReward) {
        document.cookie = "userReward=" + encodeURIComponent(selectedReward);
        window.location.href = "Default.Aspx";
    } else {
        console.log("Seçilen ödül bulunamadı.");
    }
};

let count = 0;
let resultValue = 101;

spinBtn.addEventListener("click", () => {
    spinBtn.disabled = true;
    finalValue.innerHTML = `<p>Bol Şans :)</p>`;
    let randomDegree = Math.floor(Math.random() * (355 - 0 + 1) + 0);
    let rotationInterval = window.setInterval(() => {
        myChart.options.rotation = myChart.options.rotation + resultValue;
        myChart.update();
        if (myChart.options.rotation >= 360) {
            count += 1;
            resultValue -= 5;
            myChart.options.rotation = 0;
        } else if (count > 15 && myChart.options.rotation == randomDegree) {
            const selectedReward = valueGenerator(randomDegree);
            clearInterval(rotationInterval);
            count = 0;
            resultValue = 101;
        }
    }, 10);
});
