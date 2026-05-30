//*****************************************************************************
//** 3161. Block Placement Queries                                  leetcode **
//*****************************************************************************

#define MAXX 50000

typedef struct Node
{
    int val;
    int pri;
    struct Node* left;
    struct Node* right;
} Node;

static Node pool[150005];
static int poolPtr;

static Node* newNode(int v)
{
    Node* n = &pool[poolPtr++];

    n->val = v;
    n->pri = rand();
    n->left = NULL;
    n->right = NULL;

    return n;
}

static void split(Node* root, int key, Node** a, Node** b)
{
    if (!root)
    {
        *a = NULL;
        *b = NULL;
        return;
    }

    if (root->val <= key)
    {
        split(root->right, key, &root->right, b);
        *a = root;
    }
    else
    {
        split(root->left, key, a, &root->left);
        *b = root;
    }
}

static Node* merge(Node* a, Node* b)
{
    if (!a) return b;
    if (!b) return a;

    if (a->pri > b->pri)
    {
        a->right = merge(a->right, b);
        return a;
    }

    b->left = merge(a, b->left);
    return b;
}

static Node* insert(Node* root, int v)
{
    Node *a, *b;

    split(root, v, &a, &b);

    return merge(merge(a, newNode(v)), b);
}

static int predecessor(Node* root, int x)
{
    int ans = 0;

    while (root)
    {
        if (root->val <= x)
        {
            ans = root->val;
            root = root->right;
        }
        else
        {
            root = root->left;
        }
    }

    return ans;
}

static int successor(Node* root, int x)
{
    int ans = MAXX;

    while (root)
    {
        if (root->val >= x)
        {
            ans = root->val;
            root = root->left;
        }
        else
        {
            root = root->right;
        }
    }

    return ans;
}

/* segment tree storing max gap */

static int seg[4 * (MAXX + 5)];

static void update(
    int node,
    int l,
    int r,
    int pos,
    int val)
{
    if (l == r)
    {
        seg[node] = val;
        return;
    }

    int mid = (l + r) >> 1;

    if (pos <= mid)
    {
        update(node * 2, l, mid, pos, val);
    }
    else
    {
        update(node * 2 + 1, mid + 1, r, pos, val);
    }

    seg[node] =
        seg[node * 2] > seg[node * 2 + 1]
            ? seg[node * 2]
            : seg[node * 2 + 1];
}

static int query(
    int node,
    int l,
    int r,
    int ql,
    int qr)
{
    if (ql > r || qr < l)
    {
        return 0;
    }

    if (ql <= l && r <= qr)
    {
        return seg[node];
    }

    int mid = (l + r) >> 1;

    int a = query(node * 2, l, mid, ql, qr);
    int b = query(node * 2 + 1, mid + 1, r, ql, qr);

    return a > b ? a : b;
}

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
bool* getResults(
    int** queries,
    int queriesSize,
    int* queriesColSize,
    int* returnSize)
{
    poolPtr = 0;

    Node* root = NULL;

    root = insert(root, 0);
    root = insert(root, MAXX);

    memset(seg, 0, sizeof(seg));

    update(1, 0, MAXX, MAXX, MAXX);

    bool* retval = malloc(sizeof(bool) * queriesSize);

    *returnSize = 0;

    for (int i = 0; i < queriesSize; i++)
    {
        if (queries[i][0] == 1)
        {
            int x = queries[i][1];

            int left = predecessor(root, x);
            int right = successor(root, x);

            /*
             * Gap [left,right] is split into:
             * [left,x]
             * [x,right]
             */

            update(1, 0, MAXX, right, right - x);
            update(1, 0, MAXX, x, x - left);

            root = insert(root, x);
        }
        else
        {
            int x = queries[i][1];
            int sz = queries[i][2];

            int p = predecessor(root, x);

            int best = query(1, 0, MAXX, 0, p);

            int tail = x - p;

            if (tail > best)
            {
                best = tail;
            }

            retval[*returnSize] = (best >= sz);
            (*returnSize)++;
        }
    }

    return retval;
}