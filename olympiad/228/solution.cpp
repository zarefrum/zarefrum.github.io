#include <bits/stdc++.h>
using namespace std;

int main() {
    long long n, x, y;
    cin >> n >> x >> y;

    if (n == 1) {
        cout << min(x, y);
        return 0;
    }

    // первая копия — на быстром ксероксе, дальше оба работают параллельно
    long long lo = 0, hi = (n - 1) * max(x, y);
    while (lo < hi) {
        long long mid = (lo + hi) / 2;
        if (mid / x + mid / y >= n - 1) hi = mid;
        else lo = mid + 1;
    }
    cout << lo + min(x, y);
}
