<?php
// Part 1: Data Structure & Initialization (PHP Arrays)
// Your products will be stored in a PHP array. Each product will be an associative array
// within this main list.
// 1. Create a multi-dimensional array named $products.
// 2. Initialize it with at least two sample products.
// 3. Each product must have these keys: id, name, description, price, category.
session_start();

if (!isset($_SESSION['products'])) {
    $_SESSION['products'] =[
["id"=>"1",
               "name"=>"Redmi Note11EPro",
               "description"=>" Redmi Note 11E Pro Android smartphone.
                                Announced Mar 2022. Features 6.67″
                                display, Snapdragon 695 5G chipset, 5000 mAh battery, 256 GB storage, ..",
                "price"=>1.000,
                "category"=>"phone"],
["id"=>"2",
               "name"=>"MSI",
               "description"=>"As a world leading gaming brand, MSI is the most trusted name in gaming
                            and eSports. We stand,by our principles of breakthroughs in design, and roll out the .",
               "price"=>6.000,
                "category"=>"Labtop"]
              ];
            }
$products = $_SESSION['products'];
// 2. Initialize an Errors Array: $errors = []; (This will be an associative array, e.g.,
// $errors['name'] = "Error message";).
$errors=[];
$submittedData=[];
$success='';
$categories=['phone','Laptop','headphone'];
$err='';
$editM = false;
if (isset($_GET['edit_id'])) {
    $editId = (int)$_GET['edit_id'];
    foreach ($_SESSION['products'] as $k => $p) {
        if ($p['id'] == $editId) {
            $edit = $p;
            $editM = true;
            break;
        }
    }
}
// edit
if ($editM) {
if (isset($_POST['edit'])) {
    $edit_id = $_POST['id'];
    $edit_name = $_POST['name'];
    $edit_desc = $_POST['description'];
    $edit_price = $_POST['price'];
    $edit_category = $_POST['category'];

    foreach ($_SESSION['products'] as $k => $p) {
        if ($p['id'] == $edit_id) {
            $_SESSION['products'][$k]['name'] = $edit_name;
            $_SESSION['products'][$k]['description'] = $edit_desc;
             $_SESSION['products'][$k]['price'] = $edit_price;
              $_SESSION['products'][$k]['category'] = $edit_category;
            break;
        }
    }
    header("Location: ".$_SERVER['PHP_SELF']);
    exit;
}


}else{
if($_SERVER['REQUEST_METHOD']=="POST"){

    $submittedData=[
'name' => trim($_POST['name'] ?? ''),
'description'=>trim($_POST['description']?? ''),
 'price' => trim($_POST['price'] ?? ''),
'category' => trim($_POST['category'] ?? '')
    ];


if(empty($submittedData['name'])){
$errors['name']="required name";
}
if(empty($submittedData['description'])){
$errors['description']="required description";
}
if(empty($submittedData['price'])){
$errors['price']="required price"; 
}else{
   if(!is_numeric($submittedData['price'])){
        $errors['price']="rquired price as number";
    }
    elseif($submittedData['price'] <= 0){
        $errors['price']="required positive price";
    }
}


if(empty($submittedData['category'])){
$errors['category']="rquired category";
}

if (empty($errors)){
  if (!isset($products)) {
        $products = [];
    }
    // Generate unique ID
 $products[] = [
            'id' => count($products)+1,
            'name' => htmlspecialchars($submittedData['name']),
            'description' => htmlspecialchars($submittedData['description']),
            'price' => htmlspecialchars((float)$submittedData['price']),
            'category' => htmlspecialchars($submittedData['category'])  ];

$_SESSION['products'] = $products; 
      
$success="product added successful";
     
// ● Clear the $submittedData variable to reset the form.
$submittedData =[];
 }else{
 $err='fix errors';
 }
}
}
 // delete
if (isset($_GET['delete_id'])) {
    $delete_id = $_GET['delete_id'];
    foreach ($_SESSION['products'] as $k => $p) {
        if ($p['id'] == $delete_id) {
            unset($_SESSION['products'][$k]);
            $_SESSION['products'] = array_values($_SESSION['products']);
            
            break;
        }
    }
    header("Location: ".$_SERVER['PHP_SELF']);
    exit;
}



?>
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Product Application</title>

  <!-- Bootstrap CDN -->
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
   <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
</head>
<body>
  <div class="container mt-5">
    <div class="row">
      
      <div class="col-md-12 mb-4">
        <?php if($success!='') { ?>
 <div class="alert alert-success" role="alert">
  <?php echo htmlspecialchars($success)?>
    </div>
<?php } ?>
<?php if(!empty($errors)) { ?>
 <div class="alert alert-danger" role="alert">
  <?php echo htmlspecialchars($err)?>     
    </div>
<?php } ?>
<?php if (!$editM) { ?>

        <h3>Add Products</h3>
<form action="<?= htmlspecialchars($_SERVER['PHP_SELF']) ?>" method="post">
           
          <div class="form-group mb-3">
            <label for="name" class="form-label">Name</label>
            <input type="text" class="form-control <?= isset($errors['name']) ? 'is-invalid' : '' ?>" id="name" name="name" placeholder="Enter your name">
          <div class="invalid-feedback error">  <?php echo $errors['name'] ?? '' ?> </div>
          </div>
          <div class="form-group mb-3">
            <label for="description" class="form-label">Description</label>
            <textarea name="description" class="form-control <?= isset($errors['description']) ? 'is-invalid' : '' ?>" rows="3" id="description"> 
              <?= htmlspecialchars($submittedData['description'] ?? '') ?></textarea>
            <div class="invalid-feedback error">  <?php echo $errors['description'] ?? '' ?>  </div>
          </div>
          <div class="form-group mb-3">
            <label for="price" class="form-label">Price</label>
            <input type="number" class="form-control <?= isset($errors['price']) ? 'is-invalid' : '' ?>" id="price" name="price" placeholder="Enter your price">
        <div class="invalid-feedback error">    <?php echo $errors['price'] ?? '' ?>  </div>
          </div>

          <div class="form-group mb-3">
            <label for="category" class="form-label">Category</label>
        <select class="form-select" name="category" id="category">
          <?php foreach($categories as $c){ ?>
            <option value="<?php echo htmlspecialchars($c) ?>" <?= (isset($submittedData['category']) && $submittedData['category'] == $c) ? 'selected' : '' ?>>
              <?php echo htmlspecialchars($c) ?></option>
          <?php } ?>
        </select>

        <div class="invalid-feedback error">  <?php echo $errors['category'] ?? '' ?> </div>
          </div>

          <button type="submit" class="btn btn-primary">Submit</button>
        </form>
        <?php } ?>

<?php if ($editM) { ?>
          <h3>Edit Product</h3>

<form method="post">
              <input type="hidden" name="id" value="<?php echo $edit['id']; ?>">
          <div class="form-group mb-3">
            <label for="name" class="form-label">Name</label>
            <input type="text"  value="<?php echo $edit['name']; ?>" class="form-control <?= isset($errors['name']) ? 'is-invalid' : '' ?>" id="name" name="name" placeholder="Enter your name">
          </div>
          <div class="form-group mb-3">
            <label for="description" class="form-label">Description</label>
            <textarea name="description"  value="<?php echo  htmlspecialchars($edit['description']); ?> " class="form-control <?= isset($errors['description']) ? 'is-invalid' : '' ?>" rows="3" id="description">
              <?php echo  htmlspecialchars($edit['description']); ?> 
            </textarea>
          </div>
          <div class="form-group mb-3">
            <label for="price" class="form-label">Price</label>
            <input type="number"  value="<?php echo $edit['price']; ?>" class="form-control <?= isset($errors['price']) ? 'is-invalid' : '' ?>" id="price" name="price" placeholder="Enter your price">


          <div class="form-group mb-3">
            <label for="category" class="form-label">Category</label>
        <select class="form-select"  value="<?php echo $edit['category']; ?>" name="category" id="category">
          <?php foreach($categories as $c){ ?>
            <option value="<?php echo htmlspecialchars($c) ?>" <?= (isset($submittedData['category']) && $submittedData['category'] == $c) ? 'selected' : '' ?>>
              <?php echo htmlspecialchars($c) ?></option>
          <?php } ?>
        </select>

       
          <button type="submit" name="edit" class="btn btn-success">Edit</button>
        </form>
     
<?php } ?>
        <br><hr><hr><br>

      </div>
          </div>



    <div class="row">

      <div class="col-md-12">
        <h3>Bootstrap Table</h3>
        <table class="table table-striped table-hover">
          <thead>
            <tr>
              <th>id</th>
              <th>Name</th>
              <th>description</th>
              <th>price</th>
              <th>category</th>
              <th>Edit</th>
               <th>Delete</th>
            </tr>
          </thead>
          <tbody>
        <?php foreach($products as $pr){ ?>
          <tr>
              <td><?php echo htmlspecialchars($pr['id']) ?></td>
              <td> <?php echo htmlspecialchars($pr['name']) ?></td>
              <td><?php echo htmlspecialchars($pr['description']) ?></td>
                <td> <?php echo htmlspecialchars($pr['price']) ?></td>
                  <td> <?php echo htmlspecialchars($pr['category']) ?></td>  
 <td><a href="?edit_id=<?php echo $pr['id']; ?>"><i class="fa fa-edit"></i></a></td>
        <td><a href="?delete_id=<?php echo $pr['id']; ?>" onclick="return confirm('Are you sure?')">
          <i class="fa fa-times"></i></a></td> </tr>
      <?php } ?>
        
          </tbody>
        </table>
      </div>
    </div>
    </div>
  </div>
</body>
</html>

