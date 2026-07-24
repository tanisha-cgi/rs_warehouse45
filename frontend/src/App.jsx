import React, { useEffect, useState } from 'react'
import axios from 'axios'
import './App.css'

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
})

function toApiData(response) {
  if (response?.data?.data !== undefined) {
    return response.data.data
  }

  return response.data
}

function App() {
  const [activePage, setActivePage] = useState('home')
  const [mobileNavOpen, setMobileNavOpen] = useState(false)

  const [dashboard, setDashboard] = useState({
    totalBuyers: 0,
    totalProducts: 0,
    totalBills: 0,
  })

  const [buyers, setBuyers] = useState([])
  const [buyerSearch, setBuyerSearch] = useState('')
  const [buyerForm, setBuyerForm] = useState({
    buyerId: null,
    buyerName: '',
    mobileNo: '',
    address: '',
  })

  const [products, setProducts] = useState([])
  const [productSearch, setProductSearch] = useState('')
  const [productForm, setProductForm] = useState({
    productId: null,
    productName: '',
    defaultPrice: '',
  })

  const [bills, setBills] = useState([])
  const [billBuyerId, setBillBuyerId] = useState('')
  const [billItems, setBillItems] = useState([{ productId: '', quantity: 1 }])
  const [lastSavedBill, setLastSavedBill] = useState(null)

  useEffect(() => {
    loadDashboard()
    loadBuyers()
    loadProducts()
    loadBills()
  }, [])

  function closeMobileNav() {
    setMobileNavOpen(false)
  }

  function goToPage(page) {
    setActivePage(page)
    closeMobileNav()
  }

  async function loadDashboard() {
    try {
      const response = await api.get('/dashboard')
      const data = toApiData(response)
      setDashboard({
        totalBuyers: data?.totalBuyers ?? 0,
        totalProducts: data?.totalProducts ?? 0,
        totalBills: data?.totalBills ?? 0,
      })
    } catch {
      setDashboard({ totalBuyers: 0, totalProducts: 0, totalBills: 0 })
    }
  }

  async function loadBuyers(search = '') {
    try {
      const url = search.trim()
        ? '/buyer/search?term=' + encodeURIComponent(search.trim())
        : '/buyer'
      const response = await api.get(url)
      setBuyers(toApiData(response) || [])
    } catch {
      setBuyers([])
    }
  }

  async function loadProducts(search = '') {
    try {
      const url = search.trim()
        ? '/product/search?term=' + encodeURIComponent(search.trim())
        : '/product'
      const response = await api.get(url)
      setProducts(toApiData(response) || [])
    } catch {
      setProducts([])
    }
  }

  async function loadBills() {
    try {
      const response = await api.get('/bill')
      setBills(toApiData(response) || [])
    } catch {
      setBills([])
    }
  }

  async function submitBuyerForm(e) {
    e.preventDefault()

    if (!buyerForm.buyerName.trim()) {
      alert('Buyer name is required')
      return
    }

    const payload = {
      buyerName: buyerForm.buyerName,
      mobileNo: buyerForm.mobileNo,
      address: buyerForm.address,
    }

    try {
      if (buyerForm.buyerId) {
        await api.put('/buyer/' + buyerForm.buyerId, payload)
      } else {
        await api.post('/buyer', payload)
      }

      setBuyerForm({ buyerId: null, buyerName: '', mobileNo: '', address: '' })
      await loadBuyers(buyerSearch)
      await loadDashboard()
    } catch {
      alert('Could not save buyer')
    }
  }

  function editBuyer(buyer) {
    setBuyerForm({
      buyerId: buyer.buyerId,
      buyerName: buyer.buyerName || '',
      mobileNo: buyer.mobileNo || '',
      address: buyer.address || '',
    })
    setActivePage('buyers')
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function deleteBuyer(id) {
    if (!window.confirm('Delete this buyer?')) {
      return
    }

    try {
      await api.delete('/buyer/' + id)
      await loadBuyers(buyerSearch)
      await loadDashboard()
    } catch {
      alert('Could not delete buyer')
    }
  }

  async function submitProductForm(e) {
    e.preventDefault()

    if (!productForm.productName.trim()) {
      alert('Product name is required')
      return
    }

    const priceNumber = Number(productForm.defaultPrice)
    if (Number.isNaN(priceNumber) || priceNumber < 0) {
      alert('Default price must be a valid number')
      return
    }

    const payload = {
      productName: productForm.productName,
      defaultPrice: priceNumber,
    }

    try {
      if (productForm.productId) {
        await api.put('/product/' + productForm.productId, payload)
      } else {
        await api.post('/product', payload)
      }

      setProductForm({ productId: null, productName: '', defaultPrice: '' })
      await loadProducts(productSearch)
      await loadDashboard()
    } catch {
      alert('Could not save product')
    }
  }

  function editProduct(product) {
    setProductForm({
      productId: product.productId,
      productName: product.productName || '',
      defaultPrice: product.defaultPrice ?? '',
    })
    setActivePage('products')
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function deleteProduct(id) {
    if (!window.confirm('Delete this product?')) {
      return
    }

    try {
      await api.delete('/product/' + id)
      await loadProducts(productSearch)
      await loadDashboard()
    } catch {
      alert('Could not delete product')
    }
  }

  function addBillRow() {
    setBillItems([...billItems, { productId: '', quantity: 1 }])
  }

  function removeBillRow(index) {
    const nextItems = billItems.filter((_, i) => i !== index)
    setBillItems(nextItems.length ? nextItems : [{ productId: '', quantity: 1 }])
  }

  function updateBillRow(index, field, value) {
    const nextItems = [...billItems]
    nextItems[index] = { ...nextItems[index], [field]: value }
    setBillItems(nextItems)
  }

  function getRateForProduct(productId) {
    const item = products.find((p) => String(p.productId) === String(productId))
    return item ? Number(item.defaultPrice) : 0
  }

  const liveSubTotal = billItems.reduce((sum, item) => {
    const qty = Number(item.quantity) || 0
    const rate = getRateForProduct(item.productId)
    return sum + qty * rate
  }, 0)
  const liveGst = (liveSubTotal * 5) / 100
  const liveGrandTotal = liveSubTotal + liveGst

  async function saveBill(e) {
    e.preventDefault()

    if (!billBuyerId) {
      alert('Please select buyer')
      return
    }

    const cleanedItems = billItems
      .map((x) => ({
        productId: Number(x.productId),
        quantity: Number(x.quantity),
      }))
      .filter((x) => x.productId > 0 && x.quantity > 0)

    if (!cleanedItems.length) {
      alert('Please add at least one valid bill item')
      return
    }

    try {
      const response = await api.post('/bill', {
        buyerId: Number(billBuyerId),
        items: cleanedItems,
      })

      const data = toApiData(response)
      setLastSavedBill(data)
      setBillItems([{ productId: '', quantity: 1 }])
      setBillBuyerId('')
      await loadBills()
      await loadDashboard()
      alert('Bill saved successfully')
    } catch {
      alert('Could not save bill')
    }
  }

  async function deleteBill(id) {
    if (!window.confirm('Delete this bill?')) {
      return
    }

    try {
      await api.delete('/bill/' + id)
      await loadBills()
      await loadDashboard()
    } catch {
      alert('Could not delete bill')
    }
  }

  function printBill() {
    window.print()
  }

  function renderHome() {
    return (
      <>
        <section className="stats-grid">
          <div className="stat-card">
            <h3>Total Buyers</h3>
            <p>{dashboard.totalBuyers}</p>
          </div>
          <div className="stat-card">
            <h3>Total Products</h3>
            <p>{dashboard.totalProducts}</p>
          </div>
          <div className="stat-card">
            <h3>Total Bills</h3>
            <p>{dashboard.totalBills}</p>
          </div>
        </section>

        <section className="quick-actions-wrap">
          <h2>Quick Actions</h2>
          <div className="quick-actions-grid">
            <button type="button" className="quick-card" onClick={() => goToPage('buyers')}>
              Add Buyer
            </button>
            <button type="button" className="quick-card" onClick={() => goToPage('products')}>
              Add Product
            </button>
            <button type="button" className="quick-card" onClick={() => goToPage('billing')}>
              Create Bill
            </button>
            <button type="button" className="quick-card" onClick={() => goToPage('billing')}>
              Billing History
            </button>
          </div>
        </section>
      </>
    )
  }

  function renderBuyers() {
    return (
      <section className="page-card">
        <h2>Buyers</h2>

        <form className="simple-form" onSubmit={submitBuyerForm}>
          <label>
            Buyer Name
            <input
              value={buyerForm.buyerName}
              onChange={(e) => setBuyerForm({ ...buyerForm, buyerName: e.target.value })}
              placeholder="Enter buyer name"
            />
          </label>
          <label>
            Mobile No
            <input
              value={buyerForm.mobileNo}
              onChange={(e) => setBuyerForm({ ...buyerForm, mobileNo: e.target.value })}
              placeholder="Enter mobile number"
            />
          </label>
          <label>
            Address
            <input
              value={buyerForm.address}
              onChange={(e) => setBuyerForm({ ...buyerForm, address: e.target.value })}
              placeholder="Enter address"
            />
          </label>
          <div className="row-actions">
            <button type="submit" className="btn btn-primary">
              {buyerForm.buyerId ? 'Update Buyer' : 'Add Buyer'}
            </button>
            {buyerForm.buyerId ? (
              <button
                type="button"
                className="btn btn-light"
                onClick={() => setBuyerForm({ buyerId: null, buyerName: '', mobileNo: '', address: '' })}
              >
                Cancel Edit
              </button>
            ) : null}
          </div>
        </form>

        <div className="search-row">
          <input
            value={buyerSearch}
            onChange={(e) => setBuyerSearch(e.target.value)}
            placeholder="Search buyer"
          />
          <button type="button" className="btn btn-light" onClick={() => loadBuyers(buyerSearch)}>
            Search
          </button>
          <button
            type="button"
            className="btn btn-light"
            onClick={() => {
              setBuyerSearch('')
              loadBuyers('')
            }}
          >
            Reset
          </button>
        </div>

        <div className="list-wrap">
          {buyers.map((buyer) => (
            <div key={buyer.buyerId} className="list-card">
              <div>
                <strong>{buyer.buyerName}</strong>
                <p>{buyer.mobileNo || '-'}</p>
                <p>{buyer.address || '-'}</p>
              </div>
              <div className="row-actions">
                <button type="button" className="btn btn-light" onClick={() => editBuyer(buyer)}>
                  Edit
                </button>
                <button type="button" className="btn btn-danger" onClick={() => deleteBuyer(buyer.buyerId)}>
                  Delete
                </button>
              </div>
            </div>
          ))}
        </div>
      </section>
    )
  }

  function renderProducts() {
    return (
      <section className="page-card">
        <h2>Products</h2>

        <form className="simple-form" onSubmit={submitProductForm}>
          <label>
            Product Name
            <input
              value={productForm.productName}
              onChange={(e) => setProductForm({ ...productForm, productName: e.target.value })}
              placeholder="Enter product name"
            />
          </label>
          <label>
            Default Price
            <input
              type="number"
              step="0.01"
              value={productForm.defaultPrice}
              onChange={(e) => setProductForm({ ...productForm, defaultPrice: e.target.value })}
              placeholder="Enter default price"
            />
          </label>
          <div className="row-actions">
            <button type="submit" className="btn btn-primary">
              {productForm.productId ? 'Update Product' : 'Add Product'}
            </button>
            {productForm.productId ? (
              <button
                type="button"
                className="btn btn-light"
                onClick={() => setProductForm({ productId: null, productName: '', defaultPrice: '' })}
              >
                Cancel Edit
              </button>
            ) : null}
          </div>
        </form>

        <div className="search-row">
          <input
            value={productSearch}
            onChange={(e) => setProductSearch(e.target.value)}
            placeholder="Search product"
          />
          <button type="button" className="btn btn-light" onClick={() => loadProducts(productSearch)}>
            Search
          </button>
          <button
            type="button"
            className="btn btn-light"
            onClick={() => {
              setProductSearch('')
              loadProducts('')
            }}
          >
            Reset
          </button>
        </div>

        <div className="list-wrap">
          {products.map((product) => (
            <div key={product.productId} className="list-card">
              <div>
                <strong>{product.productName}</strong>
                <p>Default Price: {Number(product.defaultPrice).toFixed(2)}</p>
              </div>
              <div className="row-actions">
                <button type="button" className="btn btn-light" onClick={() => editProduct(product)}>
                  Edit
                </button>
                <button type="button" className="btn btn-danger" onClick={() => deleteProduct(product.productId)}>
                  Delete
                </button>
              </div>
            </div>
          ))}
        </div>
      </section>
    )
  }

  function renderBilling() {
    return (
      <section className="page-card">
        <h2>Billing</h2>

        <form className="simple-form" onSubmit={saveBill}>
          <label>
            Select Buyer
            <select value={billBuyerId} onChange={(e) => setBillBuyerId(e.target.value)}>
              <option value="">Select buyer</option>
              {buyers.map((buyer) => (
                <option key={buyer.buyerId} value={buyer.buyerId}>
                  {buyer.buyerName}
                </option>
              ))}
            </select>
          </label>

          <div className="bill-items">
            {billItems.map((item, index) => (
              <div className="bill-row" key={index}>
                <select
                  value={item.productId}
                  onChange={(e) => updateBillRow(index, 'productId', e.target.value)}
                >
                  <option value="">Select product</option>
                  {products.map((product) => (
                    <option key={product.productId} value={product.productId}>
                      {product.productName}
                    </option>
                  ))}
                </select>

                <input
                  type="number"
                  min="1"
                  step="1"
                  value={item.quantity}
                  onChange={(e) => updateBillRow(index, 'quantity', e.target.value)}
                  placeholder="Qty"
                />

                <button type="button" className="btn btn-danger" onClick={() => removeBillRow(index)}>
                  Remove
                </button>
              </div>
            ))}
          </div>

          <div className="row-actions">
            <button type="button" className="btn btn-light" onClick={addBillRow}>
              Add Product Row
            </button>
            <button type="submit" className="btn btn-primary">
              Save Bill
            </button>
          </div>
        </form>

        <div className="totals-box">
          <p>Sub Total: {liveSubTotal.toFixed(2)}</p>
          <p>GST (5%): {liveGst.toFixed(2)}</p>
          <p className="grand-total">Grand Total: {liveGrandTotal.toFixed(2)}</p>
        </div>

        {lastSavedBill ? (
          <div className="page-card print-box">
            <h3>Last Saved Bill: {lastSavedBill.billNo}</h3>
            <p>Buyer: {lastSavedBill.buyerName}</p>
            <p>Date: {new Date(lastSavedBill.billDate).toLocaleDateString()}</p>
            <p>Grand Total: {Number(lastSavedBill.grandTotal).toFixed(2)}</p>
            <button type="button" className="btn btn-primary" onClick={printBill}>
              Print Invoice
            </button>
          </div>
        ) : null}

        <h3>Billing History</h3>
        <div className="list-wrap">
          {bills.map((bill) => (
            <div key={bill.billId} className="list-card">
              <div>
                <strong>{bill.billNo}</strong>
                <p>Buyer: {bill.buyerName}</p>
                <p>Date: {new Date(bill.billDate).toLocaleDateString()}</p>
                <p>Grand Total: {Number(bill.grandTotal).toFixed(2)}</p>
              </div>
              <div className="row-actions">
                <button type="button" className="btn btn-danger" onClick={() => deleteBill(bill.billId)}>
                  Delete
                </button>
              </div>
            </div>
          ))}
        </div>
      </section>
    )
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <button
          type="button"
          className="menu-btn"
          onClick={() => setMobileNavOpen(!mobileNavOpen)}
        >
          Menu
        </button>

        <h1 className="brand">RS Warehouse</h1>

        <nav className={'top-nav ' + (mobileNavOpen ? 'open' : '')}>
          <button type="button" onClick={() => goToPage('home')}>Home</button>
          <button type="button" onClick={() => goToPage('buyers')}>Buyers</button>
          <button type="button" onClick={() => goToPage('products')}>Products</button>
          <button type="button" onClick={() => goToPage('billing')}>Billing</button>
        </nav>
      </header>

      <main className="container">
        {activePage === 'home' ? renderHome() : null}
        {activePage === 'buyers' ? renderBuyers() : null}
        {activePage === 'products' ? renderProducts() : null}
        {activePage === 'billing' ? renderBilling() : null}
      </main>
    </div>
  )
}

export default App
