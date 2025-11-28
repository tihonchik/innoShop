async function makeApiRequest({ payload, link, authToken, method, }) {
    const headers = {
        "Content-Type": "application/json",
    };
    if (authToken) {
        headers["Authorization"] = `Bearer ${authToken}`;
    }
    const config = {
        method,
        headers,
    };
    // Добавляем тело запроса, если есть payload и метод не GET
    if (payload && method !== "GET") {
        config.body = JSON.stringify(payload);
    }
    try {
        const response = await fetch(link, config);
        // Проверяем успешность HTTP-статуса
        if (!response.ok) {
            const errorText = await response.text(); // Получаем текст ошибки
            return {
                error: errorText || `HTTP error! status: ${response.status}`,
                status: response.status,
            };
        }
        // Пытаемся распарсить JSON, если контент не пустой
        const contentType = response.headers.get("content-type");
        let data;
        if (contentType && contentType.includes("application/json")) {
            data = await response.json();
        }
        else {
            // Если JSON не возвращается (например, для DELETE или других методов)
            // можно просто получить текст или оставить data как undefined
            // или бросить ошибку, если ожидается JSON
            // const text = await response.text();
            // console.log("Non-JSON response:", text);
        }
        return {
            data,
            status: response.status,
        };
    }
    catch (error) {
        // Обработка сетевых ошибок и других исключений
        console.error("API request failed:", error);
        return {
            error: error instanceof Error ? error.message : "An unknown error occurred",
            status: 0, // Указывает на ошибку сети или другую проблему
        };
    }
}
// Пример использования:
// const result = await makeApiRequest({
//   link: '/api/users',
//   method: 'POST',
//   payload: { name: 'John', email: 'john@example.com' },
//   authToken: 'your-jwt-token-here' // или undefined
// });
//
// if (result.error) {
//   console.error('Error:', result.error);
// } else {
//   console.log('Success:', result.data);
// }
//# sourceMappingURL=api.js.map